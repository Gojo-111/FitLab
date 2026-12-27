# FitLab Software Requirements Specification

## 1. Introduction

### 1.1 Purpose

This document defines what FitLab must do. The [design document](SDD.md) explains how it does it.

### 1.2 Scope

FitLab simulates a hearing aid fitting on a Windows PC: hearing test entry, gain prescription, fine-tuning, listening,
and device programming. It is for education only. It must not be used to fit a real hearing aid, and it does not talk to
real hardware.

### 1.3 Users

| User | Goal |
| --- | --- |
| Student or engineer | Understand how a fitting works and hear the effect of each setting |
| Developer | Extend the formulas, signal processing or device protocol |

### 1.4 Terms

| Term | Meaning |
| --- | --- |
| Audiogram | The quietest sound a person hears at each frequency, for each ear |
| dB HL | Decibels relative to normal hearing. 0 is normal, higher is worse |
| dB SPL | Physical sound level. FitLab defines a full-scale digital sine as 100 dB SPL |
| Insertion gain | How much louder a sound is at the eardrum with the hearing aid than without |
| Compression | Giving loud sounds less gain than soft ones |
| MPO | Maximum power output, the level the hearing aid never exceeds |
| NAL-R | A published formula that turns an audiogram into target gain |

## 2. Functional requirements

### FR-1 Patient and audiogram

| ID | Requirement |
| --- | --- |
| FR-1.1 | The user can enter a patient's name, date of birth and notes. |
| FR-1.2 | The user can enter a threshold for each ear at 250, 500, 1000, 2000, 3000, 4000, 6000 and 8000 Hz. |
| FR-1.3 | Thresholds are whole numbers from -10 to 120 dB HL. Other input is marked as an error and not used. |
| FR-1.4 | The audiogram chart has a logarithmic frequency axis, dB HL increasing downwards, red O markers for the right ear and blue X markers for the left. |
| FR-1.5 | The app shows each ear's average at 500, 1000 and 2000 Hz and the matching category of hearing loss. If the average is normal but a threshold is above 25 dB HL, it reports that loss instead of "Normal". |
| FR-1.6 | The user can load example audiograms. |

### FR-2 Prescription

| ID | Requirement |
| --- | --- |
| FR-2.1 | The user can choose between the half-gain rule and NAL-R. |
| FR-2.2 | Target gain is shown per ear and frequency, in a table and a chart, and updates when the audiogram or formula changes. |
| FR-2.3 | Target gain is never negative. |
| FR-2.4 | A new formula can be added without changing existing classes, apart from registering it at startup. |

### FR-3 Virtual hearing aid

| ID | Requirement |
| --- | --- |
| FR-3.1 | Each ear has eight bands, centred on the audiogram frequencies. |
| FR-3.2 | Each band has gain (0 to 60 dB), compression threshold (30 to 90 dB SPL), ratio (1:1 to 4:1), attack (1 to 50 ms) and release (20 to 1000 ms). |
| FR-3.3 | Each ear has an MPO of 70 to 100 dB SPL. |
| FR-3.4 | One action sets every band's gain to its prescription target. |
| FR-3.5 | The user can adjust every setting with a slider and copy one ear's settings to the other. |
| FR-3.6 | A chart shows the predicted gain at input levels of 50, 65 and 80 dB SPL together with the target. |

### FR-4 Audio processing and listening

| ID | Requirement |
| --- | --- |
| FR-4.1 | The user can load a mono or stereo PCM or float WAV file of up to 2 minutes, or use a built-in demo signal. |
| FR-4.2 | With equal gain in all bands and no compression, processing does not change the balance between frequencies. |
| FR-4.3 | Above its threshold, each band compresses at its ratio. |
| FR-4.4 | No output sample exceeds the MPO. |
| FR-4.5 | The user can listen to the original, the hearing aid output, the unaided patient and the aided patient. |
| FR-4.6 | Changing the listening mode keeps the playback position and makes no click. |
| FR-4.7 | The hearing loss simulation attenuates each band by the threshold at that frequency. |
| FR-4.8 | A live spectrum compares the original with the sound being played. |
| FR-4.9 | The user can set the level of the original from 50 to 80 dB SPL. |

### FR-5 Device connection

| ID | Requirement |
| --- | --- |
| FR-5.1 | The user can connect, read settings, write settings, disconnect, and cancel a running operation. |
| FR-5.2 | Settings travel in packets with a header, a payload and a CRC-16. |
| FR-5.3 | Packets with a wrong checksum are rejected. |
| FR-5.4 | A failed exchange is tried up to four times. The wait between attempts starts at 250 ms and doubles. |
| FR-5.5 | After a write, the app reads the settings back and reports whether they match. |
| FR-5.6 | The app shows the connection state, whether the device matches the fitting, and a log of every attempt. |
| FR-5.7 | The user can set the rate of lost and corrupted packets and the longest delay, and can force a single fault. |

### FR-6 Sessions and reports

| ID | Requirement |
| --- | --- |
| FR-6.1 | The user can save a session to a file and open it again without losing data. |
| FR-6.2 | The app asks before discarding unsaved changes. |
| FR-6.3 | A failed save never damages the previous file. |
| FR-6.4 | Damaged or unsupported files produce a clear message and leave the current session unchanged. |
| FR-6.5 | The user can export a one-page report with patient, audiogram, target and programmed gain, all device settings and the date. |

## 3. Non-functional requirements

| ID | Requirement |
| --- | --- |
| NFR-1 | The app runs on Windows 10 and 11 with .NET 10. |
| NFR-2 | Rendering audio and talking to the device never block the UI thread. |
| NFR-3 | A 10-second recording is rendered for all four listening modes in under 2 seconds on a typical laptop. |
| NFR-4 | `FitLab.Core` has no dependency on WPF, NAudio or Windows. |
| NFR-5 | The solution builds without warnings, and warnings are treated as errors. |
| NFR-6 | Every push builds and runs all tests on Windows. |
| NFR-7 | The disclaimer is always visible in the app and appears on every report. |

## 4. Verification

| Requirements | Verified by |
| --- | --- |
| FR-1.2, 1.3, 1.5, 1.6 | `AudiogramTests`, `PatientViewModelTests` |
| FR-2.1 to 2.3 | `PrescriptionFormulaTests`, `FittingViewModelTests` |
| FR-3.2 to 3.6 | `HearingAidSettingsTests`, `FittingViewModelTests`, `HearingAidProcessorTests` |
| FR-4.1 | `WavFileReaderTests`, `ListeningTests` |
| FR-4.2 | `FilterBankTests`, `HearingAidProcessorTests` |
| FR-4.3, 4.4 | `CompressorTests`, `HearingAidProcessorTests` |
| FR-4.5 to 4.7, 4.9 | `ListeningTests`, `ListeningViewModelTests`, `ClipSampleProviderTests` |
| FR-4.8 | `SpectrumTests` |
| FR-5.1 to 5.7 | `PacketTests`, `HearingDeviceTests`, `DeviceViewModelTests` |
| FR-6.1, 6.2, 6.4, 6.5 | `JsonSessionStoreTests`, `MainViewModelTests`, `HtmlReportWriterTests` |
| FR-1.4, 6.3, NFR-2, NFR-3, NFR-7 | Inspection and manual testing |
| NFR-4 to NFR-6 | Project files and the CI build |
