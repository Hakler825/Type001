# Prepared assets and mix

SinMage Studios / Type001 prototype. Codex authored the offline synthesis score in Render002.cs for this assignment. No recordings, samples or vocals. Windows .NET Framework x64 compiler, PCM signed 16-bit stereo WAV, 48 kHz. Both tracks have 4,320,000 frames, 192 beats at 128 BPM (90 seconds). Each bar has four beats. Shared pitch centers around A, synchronized kick, rising noise and accelerating rolls over the last four beats of each 16-beat phrase. Prism carries the brighter upper-register FM motif. Alloy uses lower-register figures and a heavier bass line. The final half-phrase marker at beat 184 is a bonus beat rather than a full phrase change.

| File | Role | Sample peak dBFS | RMS dBFS |
|---|---|---:|---:|
| Prism.wav | Player | -5.49 | -15.76 |
| Alloy.wav | Opponent | -5.68 | -15.76 |
| Probe.wav | 440 Hz, 4.5 seconds | -6.02 | n/a |

Input levels measured before mixing during generation. RMS matching is a proxy only. Perceived loudness and musical quality need human assessment. Each probe stage ramps in and out. The default master is 70%. Physical loudness depends on the device and amplifier. EQ is a pair of first-order shelves limited to ±8 dB by the options model. Source gain changes follow an approximately 25 ms smoothing time constant. Relative weights sum to one, including when both channels are audible. Per-stem saturation before gain bounds amplitude to 0.86 at full gain for normal stereo playback. Playback fades over 200 ms on exit. Output observations in the XML are digital filter taps, not microphone or sound pressure measurements.

Predefined opportunities at beats 16, 32, 48, 64, 80, 96, 112, 128, 144, 160, 176 and 184. Model window ±0.15 s. Input sampled from keyboard edges at frame updates against DSP time. Latency from display, device buffers and frame stalls remains uncalibrated.