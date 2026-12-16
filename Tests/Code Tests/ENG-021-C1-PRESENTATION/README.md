# ENG-021-C1-PRESENTATION · Engineering review

**Owner playtest pending.** Scope is the 0.0.2 single-A presentation. G0 remains a separate owner decision. No C2, C3, ENG-003, completion credit, metric change or CAR closure.

**Provenance.** Windows x64, Unity 6000.7.0f1. Execution main `353606840dc642c7e675aadc6cfa54ea7fee2c50`. Test commit `74c305bb6fd24a17cfff998a30c8ede307769082`. Implementation and build source `893a981ae9a4f8b80a51633ee99f0b95c6eb77ff`. The evidence commit is the PR head. The local report records its exact SHA. All tests ran in the same licensed Editor session on the isolated Prototype002 checkout. MCP reported no Unity session. The already-open copy had a local package difference and was left untouched. Used GIT_LFS_SKIP_SMUDGE=1, a new checkout, local verified WAV rendering and fresh Library import. No independent second import or reproducibility claim.

**AUTOMATED preflight.** Preserved Type001-C1-FixOnly-Windows-x64.zip. Get-FileHash matched ZIP `ef035ccfd13d4b01817db0ae96603b9ad261ee4928d858c1fbf90e6c09cb19da` (73,653,683 bytes) and extracted Type001.exe `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54`. Extracted all 213 files. The shell launch gave no verifiable window. The desktop launch exposed the main menu after the initial window wait timed out. Inspected 0.0.2 and used Exit Game. This establishes a local reference only.

## Results

[Baseline.xml](Baseline.xml) contains 2 passes and 7 intended failures on compiled fix-only runtime. EscapeResult and NoEscapeRetry passed. The missing flash, early hit reset and locked terminal Escape caused the other failures. No existing assertion was replaced. SIMULATED-INPUT uses virtual devices in Unity and automated desktop interaction for the standalone. No PHYSICAL claim.

| Check | Result | Evidence |
|---|---|---|
| T021-14 | PASS | +5 once, one green pulse, hit marker continues to the edge. [Hit](Frames/Hit.gif), [pulses](pulses.csv). |
| T021-15 | PASS | −10 once, one red pulse, late/held/repeated A produces no extra event. [Miss](Frames/Miss.gif), [terminal](Frames/Terminal.gif). |
| T021-16 | PASS | 75/75 default and 3/3 override pulses in the required unscaled-time interval. Changing only the private-to-assembly duration to 250 ms left scoring and traversal intact. |
| T021-17 | PASS | [Composited pixels](contrast.csv) from Game PNGs. White vs green #16803C 5.015:1, red #C62828 5.622:1, zone #5C61EB 4.811:1. HIT #59F8C2 and MISS #FF7894 vs #090E19 14.36:1 and 7.686:1. Unchanged text size, placement and 1.45 s window. Only the slate strip pulses. |
| T021-18 | PASS in Editor | Early with repeated Escape, near edge, exact x=1140 with A+Enter, and result screen. One menu load, fresh 50/50, reset timeline, unchanged options, two playing channels. Without Escape, A/Enter/mouse stayed locked, then retry worked. [Navigation](navigation.csv), [Escape](Frames/Escape.gif). |
| T021-19 | PASS | [Events](events.csv) 93/93 match by order, classification, score, dominance and outcome at resolution. Terminal defeat 37.659333 s. No-Escape retry lock and real post-result retry verified separately. |
| T021-20 | PASS | At 84.375 s drop 11 reaches its logical edge. First eligible sample shows only drop 12. [30 FPS hit](Frames/Boundary30.gif) and [60 FPS miss](Frames/Boundary60.gif) reach x=1140 at 88.134–88.15534 s, before Victory at 90 s with 95 or 80. [Frame samples](boundary.csv). |

| Final suite | Duration | 30 target | 60 target | 144 target |
|---|---:|---|---|---|
| [Run 1](Run1.xml) 9/9 | 403.849 s | 29.96 / 166.68–168.32 | 59.89 / 150.01–157.92 | 142.09 / 153.66 |
| [Run 2](Run2.xml) 9/9 | 403.938 s | 29.97 / 166.67–167.20 | 59.85 / 150.01–159.27 | 142.87 / 150.58 |
| [Run 3](Run3.xml) 9/9 | 403.827 s | 29.96 / 166.67–167.64 | 59.89 / 150.03–155.71 | 143.26 / 155.19 |

Each cell gives mean sampled FPS / active milliseconds, vsync off. Twelve opportunities each for 30 and 60, one high-rate hit per run. No sustained 144 claim. Unscaled state sampled every frame with end quantization bounded by that frame interval. Contrast uses opaque glyph interior against the rendered background and sRGB relative luminance. Images compare baseline above Run 1 or show chronological samples. Center crop to 812×377 and palette reduction for Git. Measurements use original PNGs.

**Timing review.** Same DSP targets and input rule on both revisions. Largest resolution difference 42.6666 ms on Run 2 drop 7 at 30 target. First eligible sampled input was queued at 52.4433333 vs 52.4646667 s and scored at 52.4646667 vs 52.5073333 s. Both are inside ±150 ms. The initial offline check flagged both copies of the same miss at 30.1500000. Seven-decimal CSV cannot show strict inequality after rounding. Preserved the initial analysis locally and annotated this precision limit. No scoring code or input schedule changed.

## Regression and delivery

**AUTOMATED / MODEL** [Edit](Edit.xml) 6/6 in 0.055 s. **AUTOMATED / SIMULATED-INPUT / MODEL** [Legacy](Legacy.xml) 7/7 in 185.716 s. No PY-INT tests counted. FullTimeline reached 100 with max sample skew 1024 and peak 0.29231. The existing walkthrough uses direct model advancement for some endings. New terminal tests ran naturally.

**Windows x64 PASS.** Unity Build Windows, errors=0. Extracted all 213 files of `Type001-C1-FixPlusPresentation-Windows-x64.zip` (73,653,849 bytes). Python verified all archive members against [manifest](manifest.json). PowerShell Get-FileHash independently agreed on the ZIP and extracted EXE. The fix-only archive was rehashed unchanged. The Unity launcher is identical in both packages. Identify the build by ZIP or gameplay assembly.

- ZIP SHA-256 `4eba24bc10d00cde9e2b1e8424864c36546b6cf7294e49ad4c4d4eb7de67a06d`
- Type001.exe `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54`
- Type001_Data/Managed/Type001.dll `f0777bd01687a15143edac2c6cc6753c9935bd156a76eed9b09420a7489e8286`

**Standalone SIMULATED-INPUT.** Verified the extracted executable path, menu and 0.0.2, Options, Test Audio, live battle 50 → 40 with MISS and continued motion, defeat, Retry back to 50/50, second defeat, Return to Main Menu and Exit Game. The window closed. Stereo loopback during Test Audio showed left-only, right-only and both channels (sample half-second RMS pairs 6662/0, 0/6648, 6659/6659 in PCM units). Both channels carried signal in battle. No subjective listening or physical acceptance claim. Desktop Escape injection did not visibly leave Options or a regular battle. Used the visible buttons. Standalone keyboard delivery is **INSUFFICIENT EVIDENCE**. Terminal Escape passed in the Unity Input System tests. Check hardware A and Escape on the packaged build. No player log error, exception or warning matches.

**Console and limitations.** Editor Console showed 0 warnings and 0 errors at the end of legacy tests. Compile logs include existing Panel static cleanup warnings UAL0010/13 and obsolete API CS0618 in PlaybackTests and SceneTests. Initial new test static reflection warnings were fixed before baseline. No new code errors observed. Saved and reverted incidental Unity serialization in DefaultVolumeProfile, UniversalRP, UniversalRenderPipelineGlobalSettings, GraphicsSettings, MultiplayerManager and ProjectSettings in the isolated checkout. Neither the changed settings nor any packages or scenes were committed. No independent binary reproduction or release-readiness claim.

**Process variance.** [#41](https://github.com/Hakler825/Type001/pull/41) merged the two source commits at `bc3ef814885491e11d812de2382abd1251e0e497` while the build was in progress, before evidence attachment. I did not merge it. Compared tree IDs, both `b1a7dfd89e48a8d4c4ab090ec4f992930fb3ed20`. Third logical commit delivers evidence separately. No history rewrite.

## Change and evidence index

Source diff 5 files +364/−15. Stage.cs retains the resolved target, uses unscaled time for the pulse, gives the last approach priority and places Back ahead of the terminal lock. Existing read-only MeterX observes traversal. New read-only Flashing observes pulse state. Internal flashDuration is the sole test override. Panel.cs supplies the three rendered colours. C1RegressionRunner.cs adds two suite selections. PresentationTests.cs and its .meta define and identify nine cases. Battle, Rules and Deck unchanged. SOURCE-READ Deck.Fade is guarded against re-entry. The DSP-linked timer can still show 00:00 at terminal fade as previously scoped.

Evidence files are six redacted XML exports, five measurement CSVs, six GIFs, manifest.json, package.py for packaging, analyze.py for XML and parity, metrics.py for frame summaries, contrast.ps1 for pixel measurement, this README and the [owner checklist](Owner-checklist.md). Public scan used git diff --cached --check, path and secret pattern checks, and game-only frame review. No identifying paths, credentials, private audio/video or distribution archives included. Local outputs/C1-Presentation retains originals under Baseline, Run1–3, Edit and Legacy. Offline scripts use CPython 3.12.10 with -IB, interpreter provenance kept local. Run analyze.py and metrics.py on the local evidence root with raw subfolders. Public XML paths and line endings are normalized. GIFs are selected frames, not continuous recordings.

**STOP for owner review.** Hardware playtest and G0 remain separate decisions.
