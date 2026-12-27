# Two-minute demo script

**Before recording:** start FitLab, open the Listen page, click **Use demo signal** (or open your own speech recording,
which sounds more convincing), play **Original**, and turn the volume up until it is clearly loud. Use headphones. Go back
to page 1.

| Time | Do | Say |
| --- | --- | --- |
| 0:00 | Show the Patient page. Type a made-up name. | "FitLab simulates how a hearing aid is fitted. It's a C# and WPF app I wrote." |
| 0:10 | Click **Mild high-frequency loss**. | "This is an audiogram. Lower means worse hearing. This patient loses high frequencies, where consonants are." |
| 0:25 | Ctrl+2. Switch from NAL-R to **Half-gain rule** and back. Click **Apply targets**. | "A published formula turns the hearing test into target gain. Each formula is a class behind one interface." |
| 0:40 | Ctrl+3. Drag the 4000 Hz gain slider up, then back. | "Eight bands with compression. Soft sounds get more gain than loud ones." |
| 0:55 | Ctrl+4. Play **Original**, then **Patient without hearing aids**. | "Here's the original, and here's what the patient hears. The S sounds are gone." |
| 1:10 | Click **Patient with hearing aids**. Point at the spectrum. | "With the hearing aid, they start to come back. All of the signal processing is my own code." |
| 1:25 | Pause. Ctrl+5. Click **Connect**, **Drop next packet**, **Write settings**. | "Now I program the device over a simulated radio link, and I'll lose a packet on purpose." |
| 1:35 | Point at the red line in the log. | "It timed out, waited and tried again. Then it read the settings back to check them." |
| 1:45 | Ctrl+E. Save. The report opens in the browser. | "And a one-page report of the fitting." |
| 1:55 | Show the test run or the CI badge. | "132 tests run on every push." |
