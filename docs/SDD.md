# FitLab Software Design Document

This document explains how FitLab meets its [requirements](SRS.md). The reasons behind the larger choices are in the
[decision log](DECISIONS.md).

## 1. Architecture

| Project | Responsibility | Depends on |
| --- | --- | --- |
| `FitLab.Core` | Models, formulas, DSP, device protocol, sessions, reports | .NET only |
| `FitLab.Audio` | WAV reading and playback | Core, NAudio |
| `FitLab.App` | WPF views, view models, startup | Core, Audio, CommunityToolkit.Mvvm, ScottPlot |

Core defines the interfaces `IAudioFileReader` and `IAudioPlayer`, and Audio implements them. View models therefore
depend on Core, not on NAudio. `App.xaml.cs` is the only place that connects interfaces to classes.

### 1.1 Shared state

```mermaid
flowchart LR
    W["FittingWorkspace<br/>patient, audiogram, formula, settings"]
    P[PatientViewModel] <--> W
    R[PrescriptionViewModel] <--> W
    H[HearingAidViewModel] <--> W
    L[ListeningViewModel] --> |reads| W
    D[DeviceViewModel] <--> W
    M[MainViewModel] <--> W
```

`FittingWorkspace` holds the current fitting. Its values are immutable records, so changing one gain creates a new
`HearingAidSettings` and raises one `PropertyChanged` event. Pages never call each other. Unsaved changes are found by
comparing the current session with the last saved one.

## 2. Key types

| Type | Role |
| --- | --- |
| `Audiogram`, `EarAudiogram` | Eight thresholds per ear, checked when created |
| `HearingAidSettings`, `EarSettings`, `BandSettings` | The hearing aid program, checked when created |
| `ParameterRange` | Limits and step of one setting, shared by validation and sliders |
| `IPrescriptionFormula` | Strategy interface, implemented by `HalfGainFormula` and `NalRFormula` |
| `IEarProcessor` | One ear's audio processor, implemented by `HearingAidProcessor` and `HearingLossSimulator` |
| `IHearingDevice` | A programmable device, implemented by `SimulatedHearingDevice` and its decorator `RetryingHearingDevice` |
| `IDeviceLink` | Carries bytes to the device, implemented by `SimulatedRadioLink` |
| `ISessionStore`, `IReportExporter` | File output, replaced by fakes in view model tests |

## 3. Prescription

NAL-R (Byrne and Dillon, 1986):

```
X     = 0.05 * (HTL500 + HTL1000 + HTL2000)
IG(f) = X + 0.31 * HTL(f) + k(f)
```

| Hz | 250 | 500 | 1000 | 2000 | 3000 | 4000 | 6000 | 8000 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| k | -17 | -8 | +1 | -1 | -2 | -2 | -2 | -2 (extension) |

The constants were checked against three secondary sources, because the 1986 paper is not freely available: a
dissertation that reprints the table (Metselaar, Erasmus University Rotterdam), US patent 11445313, and the open-source
Clarity Challenge code. All agree wherever they overlap. The published table stops at 6 kHz. Negative results become 0.

## 4. Signal processing

All processing runs at 48 kHz. Files at other rates are resampled when they are read.

```mermaid
flowchart LR
    In[Input] --> S[Split into 8 bands]
    S --> C1[Compressor 1] --> Sum((+))
    S --> C2[...] --> Sum
    S --> C8[Compressor 8] --> Sum
    Sum --> Lim[Limiter] --> Out[Output]
```

### 4.1 Level reference

A sine with amplitude 1.0 is defined as 100 dB SPL (`SoundLevel`). This leaves 35 dB of headroom above normal speech at
65 dB SPL.

### 4.2 Filter bank

Band edges lie halfway between neighbouring audiogram frequencies on a log scale. Each edge is an 8th-order
Linkwitz-Riley crossover, built from biquads designed with the RBJ Audio EQ Cookbook. The low-pass output becomes a band
and the high-pass output goes on to the next crossover.

A Linkwitz-Riley pair adds up to an all-pass filter: the level stays the same but the phase shifts. A band that leaves
the chain early misses the phase shift of the later crossovers, so it passes through matching all-pass filters. The
eight bands then add up to the input level at every frequency.

Neighbouring bands overlap, so gain changes smoothly between them. A slope steeper than 48 dB per octave cannot be
reproduced.

### 4.3 Compressor

```
gain(L) = G                              for L <= threshold
gain(L) = G - (L - threshold)(1 - 1/CR)  for L >  threshold
```

`LevelDetector` measures the level with separate attack and release times. The gain formula is applied in linear units,
which avoids a logarithm per sample. New bands start with a 60 dB SPL threshold and a 1.5:1 ratio, which keeps gain
within 2 dB of target for a 65 dB SPL tone.

### 4.4 Limiter

The limiter tracks the output peak with an instant attack and a 50 ms release, and scales any peak above the MPO down
to it. No sample can exceed the MPO. The cost is a little distortion at sudden loud onsets.

### 4.5 Hearing loss simulation

The same filter bank attenuates each band by the threshold there. This models lost audibility only.

### 4.6 Rendering and playback

`ListeningRenderer` renders the whole recording for every listening mode. The clips are the same length, so changing
mode means swapping the clip at the current position, with a 10 ms crossfade. A setting change starts a new render after
150 ms without further changes and cancels the old one.

### 4.7 Charts

- **Gain curves** come from the filters' complex response combined with the compression rule. A test checks them
  against gain measured on processed audio.
- **The spectrum** is a 4096-point Hann-windowed FFT grouped into sixth-octave bands. It shows the louder ear.

## 5. Device protocol

### 5.1 Packet

Multi-byte numbers are little-endian.

| Offset | Size | Field | Value |
| --- | --- | --- | --- |
| 0 | 2 | Magic | `0x46 0x4C` ("FL") |
| 2 | 1 | Version | 1 |
| 3 | 1 | Command | 1 hello, 2 read settings, 3 write settings |
| 4 | 1 | Sequence | Chosen by the app, repeated in the reply |
| 5 | 2 | Payload length | N |
| 7 | N | Payload | |
| 7 + N | 2 | Checksum | CRC-16/CCITT-FALSE of all bytes before it |

### 5.2 Settings payload

164 bytes: the right ear, then the left. Every field is an unsigned 16-bit number.

| Offset in ear | Size | Field | Unit |
| --- | --- | --- | --- |
| 10 x band + 0 | 2 | Gain | 0.1 dB |
| 10 x band + 2 | 2 | Compression threshold | 0.1 dB SPL |
| 10 x band + 4 | 2 | Compression ratio | 0.01 |
| 10 x band + 6 | 2 | Attack | 0.1 ms |
| 10 x band + 8 | 2 | Release | 0.1 ms |
| 80 | 2 | MPO | 0.1 dB SPL |

### 5.3 Failures

```mermaid
sequenceDiagram
    participant VM as DeviceViewModel
    participant R as RetryingHearingDevice
    participant D as SimulatedHearingDevice
    participant L as SimulatedRadioLink
    VM->>R: WriteSettingsAsync
    R->>D: attempt 1
    D->>L: packet
    Note over L: packet lost
    D-->>R: no reply within 800 ms
    R-->>VM: AttemptFailed
    Note over R: wait 250 ms
    R->>D: attempt 2
    D->>L: packet
    L-->>D: reply
    D-->>R: done
    R-->>VM: done
```

| Problem | Response |
| --- | --- |
| Request or reply lost | Time out after 800 ms, then retry |
| Request corrupted | The device ignores it, so it looks like a lost packet |
| Reply corrupted | Checksum fails, then retry |
| Reply to another request | Sequence number differs, then retry |
| Four failed attempts | Stop and report the failure |
| User cancels | Stop at once without retrying |

Retrying a write is safe because writing the same settings twice has the same result as writing them once.

## 6. Threading

| Work | Thread |
| --- | --- |
| Views, view models, device calls between waits | UI thread |
| Rendering | Thread pool, one task per ear |
| Reading WAV files | Thread pool |
| Filling the sound card buffer | NAudio's playback thread |

- Device code uses `await` and never blocks. It does not use `ConfigureAwait(false)`, so `AttemptFailed` is raised on
  the UI thread and the log can be updated directly.
- `ClipSampleProvider` is the only object shared by two threads. A lock protects its clip and position.
- Everything passed to a render task is immutable, or is not changed after it has been created.

## 7. Errors

Expected failures have their own exception types: `SessionStoreException`, `ReportExportException`,
`AudioFileException`, `AudioDeviceException` and `DeviceCommunicationException`. View models catch these and show the
message in the status bar or device log. Anything else is a bug and reaches a last-resort handler that shows a dialog.

## 8. Testing

Core tests compare DSP and formulas with hand-calculated or published values. App tests run the real view models with
fakes for dialogs, playback, files and the timer. Views have no automated tests.
