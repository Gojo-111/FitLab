# FitLab

[![CI](https://github.com/Gojo-111/FitLab/actions/workflows/ci.yml/badge.svg)](https://github.com/Gojo-111/FitLab/actions/workflows/ci.yml)

FitLab is a Windows desktop app that simulates fitting a hearing aid. You enter a hearing test, calculate how much
gain the patient needs, tune a virtual hearing aid, listen to the result as the patient would hear it, and program a
simulated device over an unreliable radio link.

![FitLab from audiogram to device](docs/images/demo.gif)

> **Educational project. Not a medical device. Not affiliated with any hearing aid manufacturer.**

## Features

- **Audiogram:** thresholds for both ears at eight frequencies, drawn with the standard O and X markers.
- **Prescription:** half-gain rule and NAL-R. A new formula is one new class.
- **Virtual hearing aid:** eight bands per ear with gain, compression threshold and ratio, attack, release, and an
  output limiter. The chart shows the gain for soft, normal and loud sounds.
- **Listening:** switch instantly between the original, the hearing aid output, and what the patient hears with and
  without hearing aids, with a live spectrum. Use your own WAV file or the built-in demo signal.
- **Simulated device:** binary packets with a CRC-16, random delays, lost and corrupted packets, and retries with
  backoff.
- **Sessions and reports:** save and open JSON sessions, and export a one-page report that prints from any browser.

## Build and run

You need Windows 10 or 11 and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
dotnet build
dotnet test
dotnet run --project src/FitLab.App
```

WPF does not run on Linux or inside WSL.

## Keyboard shortcuts

| Keys | Action |
| --- | --- |
| Ctrl+1 to Ctrl+5 | Go to a page |
| F5 | Play or pause |
| Ctrl+N, Ctrl+O | New session, open session |
| Ctrl+S, Ctrl+Shift+S | Save, save as |
| Ctrl+E | Export report |

## Architecture

```mermaid
flowchart TD
    App["FitLab.App<br/>WPF views and view models"] --> Audio["FitLab.Audio<br/>WAV files and playback (NAudio)"]
    App --> Core["FitLab.Core<br/>models, formulas, DSP, device protocol"]
    Audio --> Core
    CoreTests["FitLab.Core.Tests"] -.-> Core
    AppTests["FitLab.App.Tests"] -.-> App
```

`FitLab.Core` has no UI or audio library, so all the logic can be tested without a window or a sound card.

## Documentation

- [Requirements (SRS)](docs/SRS.md)
- [Design (SDD)](docs/SDD.md)
- [Decisions](docs/DECISIONS.md)
- [C# and .NET learning notes](docs/LEARNING_NOTES.md)
- [Demo script](docs/DEMO_SCRIPT.md)
- [Changelog](CHANGELOG.md)

## Limits

- The hearing loss simulation only makes sounds quieter. Real hearing loss also changes how loudness grows and how
  clear sounds are.
- Sound levels are simulated. Nothing is calibrated to your headphones.
- NAL-R was published for 250 Hz to 6 kHz. FitLab extends it to 8 kHz.
