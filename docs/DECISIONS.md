# Decisions

## 1. .NET 10

**Options:** .NET 8, .NET 10.
**Why:** .NET 10 is the current long-term support release.

## 2. ScottPlot for charts

**Options:** ScottPlot, OxyPlot.
**Why:** ScottPlot has a build for .NET 10, redraws quickly enough for the live spectrum, and needs little code. It has
no logarithmic axis, so the chart control plots log10(frequency) and labels the ticks itself.

## 3. Linkwitz-Riley crossovers

**Options:** independent band-pass filters, Linkwitz-Riley crossovers, FFT processing.
**Why:** Parallel band-pass filters do not add back up to the original sound. Linkwitz-Riley bands do, and they are still
made of simple biquads. FFT processing is harder to follow and adds delay.
**Tradeoff:** Extra all-pass filters are needed to align the bands.

## 4. Eight bands on the audiogram frequencies

**Options:** bands of equal width, one band per audiogram frequency.
**Why:** Each threshold, target and slider then refers to the same band, with nothing to interpolate.
**Tradeoff:** The upper bands are narrow and overlap more.

## 5. Render ahead instead of processing during playback

**Options:** process in the audio callback, render the whole clip first.
**Why:** Switching modes is instant and exact, a slow render cannot cause gaps in the sound, and the code is easy to
test.
**Tradeoff:** A slider change takes a moment to be heard, and recordings are limited to 2 minutes.

## 6. Hearing loss as attenuation

**Options:** attenuate each band by the threshold, or also model loudness recruitment.
**Why:** It is easy to explain and shows the main effect, which is that consonants disappear.
**Tradeoff:** It is harsher than real hearing loss for loud sounds. The app and README say so.

## 7. Compression starts at 60 dB SPL

**Options:** 55, 60 or 65 dB SPL.
**Why:** NAL-R targets are for normal speech. At 55, bands with little or no target gain were turned down at normal
speech levels. At 65, soft and normal sounds would get the same gain.

## 8. Retries as a decorator

**Options:** retry inside the device class, in the view model, or in a wrapper.
**Why:** `RetryingHearingDevice` works with any `IHearingDevice`, and each class can be tested alone.

## 9. A damaged request gets no reply

**Options:** send an error reply, stay silent.
**Why:** If the checksum fails, the device cannot trust any field, including the sequence number it would reply to. The
app needs a timeout for lost packets anyway.

## 10. JSON files instead of SQLite

**Options:** JSON, SQLite.
**Why:** A session is one small document that is always loaded whole. JSON needs no package and is easy to inspect.

## 11. HTML report

**Options:** PDF library, WPF printing, HTML.
**Why:** HTML needs no extra package, can be tested as text, and prints to PDF from any browser.

## 12. xUnit v3 on Microsoft.Testing.Platform

**Options:** xUnit v2 with VSTest, xUnit v3.
**Why:** v3 is the current version. With .NET 10 it runs on the new test platform, which `global.json` turns on. No
adapter packages are needed.

## 13. Core is optimised in Debug builds

**Options:** default Debug settings, optimise Core in every build.
**Why:** The unoptimised DSP was about 30 times slower, which made `dotnet run` frustrating.
**Tradeoff:** Stepping through Core in the debugger can skip lines. Remove `<Optimize>` from `FitLab.Core.csproj` for
that.

## 14. Tiny filter values are set to zero

**Options:** ignore the problem, add inaudible noise, round tiny values to zero.
**Why:** During digital silence, filter values shrink into denormal numbers, which processors handle very slowly. Six
seconds of silence took over a minute to render. With rounding it takes under half a second.
