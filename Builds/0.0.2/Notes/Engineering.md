# Engineering report • 0.0.2 • 15 December 2026

Codex built a two-scene proof of concept for Windows x64 in the owner-selected My project using installed Unity 6000.7.0f1. The independent branch prototype/build-0.0.2 is based on main 36767f5162950943850372d810f2d0dd102960c4. Runtime and scene revision 7d1cb58e6eb5bf54d0406cbdf354e37a2422d58a. The follow-up changes tests and evidence. No merge, production scoring change, MDI update or CAR certification.

Final run: 6/6 EditMode and 3/3 PlayMode passed. FullTimeline ran for 90 seconds and finished at 100%. Walkthrough showed 55% after a simulated A hit and 45% after a miss. Clean-import validation remains blocked. [Draft PR #14](https://github.com/Hakler825/Type001/pull/14) is open for review.

## What shipped locally

The player contains a menu, saved audio options, three-stage speaker probe and one 90-second musical battle. No retired prototype source or commercial samples were used. See ../README.md for setup, controls, source breakdown and build commands. See ../BuildStems/README.md for audio provenance and timing. See ../Prototypes/WindowsFiles.json for the Windows distribution inventory. Local execution path is My project/Build/Windows/Type001.exe. Extract the supplied ZIP first. Leave Type001_Data, MonoBleedingEdge and supporting libraries beside the EXE. The executable retains the template's My project window title and DefaultCompany preference namespace with isolated Type001.002 keys.

## Validation matrix

Evidence in Tests/Code Tests/0.0.2 is relative to repository root. XML records are from Unity Test Runner with local home paths redacted. No physical keyboard or listening acceptance is claimed.

| ID | Status | Result |
|---|---|---|
| B002-T01 | BLOCKED | Clean batch Editor initialization lost licensing IPC, exit 199, and Burst named pipe access failed. Existing licensed Editor worked. A clean checkout with rendered WAVs still needs import validation. |
| B002-T02 | PASS | Successful Windows build and both test assemblies compiled in the open project. |
| B002-T03 | PASS | Simulated S, Enter and Escape and mouse navigation. Battle scene opened, Options opened, standalone Exit Game closed the window. |
| B002-T04 | PASS | RulesTests.Settings checked clamps, defaults and PlayerPrefs. Standalone slider and reset observed. |
| B002-T05 | PASS | Left, right and stereo indicators and digital filter measurements. Physical routing pending. |
| B002-T06 | PASS | Preloaded PCM. Nine paired samples in FullTimeline matched each other and clock to logged resolution. Maximum sequential read discrepancy 1024 samples, one buffer at 48 kHz. No claim about speaker latency. |
| B002-T07 | PASS | Edges and walkthrough 50 to 55. |
| B002-T08 | PASS | EarlyHoldAndMiss and walkthrough 55 to 45. |
| B002-T09 | PASS | Repeated press, held input and early edge checked in model. |
| B002-T10 | PASS | Digital balance observed, including zero rival at 100 player. Perceptual effect pending. |
| B002-T11 | PASS | Five misses produced zero and immediate defeat. Background.xml captured an unintended no-input defeat. |
| B002-T12 | PASS | Real-time simulated full round reached 100 and victory in PreloadPlay.xml. |
| B002-T13 | PASS | 60 fps simulated timeline with eight hits and four misses produced Draw. |
| B002-T14 | PASS | ScheduledPairAndReset reloaded battle, verified fresh DSP time, one stage, 50 percent and marker zero. |
| B002-T15 | PASS | Menu return left one channel. Battle retry left one stage. |
| B002-T16 | PASS | Sampled digital peak bound below unity during observed default mix. No physical, exhaustive EQ or true-peak certification. |
| B002-T17 | PASS | Windows build zero errors and standalone menu rendered on two launches. |
| B002-T18 | PASS | Used mouse to change 70 to 36 percent. Exit Game, launch again and Options showed 36 percent. Restored defaults. |

## Corrective actions offered for review

| Finding | Action, verification and evidence | Remaining |
|---|---|---|
| NC-01 | Root rules plus Unity/Prototype002/.gitignore. git check-ignore matched Library and Build probes, archive stayed visible. Source comparison added only new files. | Recheck on full checkout. |
| NC-03 | Separate project with scenes, meta files, ProjectSettings and locked packages. Renderer reproduced all three hashes. | T01 blocked. |
| NC-04 | Tests/Edit and Tests/Play explicitly reference test runners and NUnit. Edit.xml and Play.xml report discovery and execution. | Review focus sensitivity. |
| NC-05 | Existing forward-only LFS rules matched WAV. git-lfs clean produced the expected three SHA-256 pointers locally. | Git filter subprocess was blocked by Windows sandbox IPC. LFS quota unavailable. No LFS uploads or history migration. |
| NC-06 | Unity XML, local screen captures, manifest, build inventory and AI record. | Reviewer and owner acceptance pending. |
| NC-07a | Panel.cs and Deck.cs identify each probe stage. Compare Left, Right and Stereo with probe taps in XML. | Physical routing pending. |
| NC-07b | Render002.cs generated a ramped -6.02 dBFS peak reference. At defaults the isolated tap was about 0.278 linear, about -11.1 dBFS. | Comfortable loudness and tonal quality need human review. |

Recommended next work is a clean import on a licensed host followed by a short listening and playability session on speakers and headphones. Check drop timing, track recognition and the effect of missing a window before adjusting balance.

## Validation limits and review status

All 215 distribution files matched SHA-256 after packaging. The full-round digital probe recorded a conservative sum of channel peaks near 0.292 at default settings. This is a frame-sampled bound, not a continuous true-peak measurement. Source prep validated all 59 direct manifest versions against the lock and found 75 reachable packages. No cloud identifiers from the host were included in the portable settings.

The failed clean initialization was an early dependency bootstrap on the portable template. It stopped before importing gameplay. The existing open project produced the build. The current Git console filter helper did not start, so local LFS clean checks were performed directly. A separate Git staging directory was used for validation. No individual WAV pointers were committed without backing objects.

The Editor log had CS0618 deprecation warnings in test lookups using FindFirstObjectByType. The final native Console request failed with no_unity_session. Editor-extract.txt records the observed runner and build messages. A clean Console screenshot was not verified. Initial compiler errors involving Deck discovery and ambiguous Stage naming were fixed before the successful build. Read the earlier failed XML alongside the final suite. The active UI is simple IMGUI and the timing logic polls the DSP clock once per frame. The full PlayMode suite uses synthetic inputs. No physical keypress or manual listening test is represented.
## C1 checkpoint — 2026-12-15
Merged fix-only implementation; 13 distinct automated passes in public XML, first-commit compilation variance pending review. Owner physical playtest and G0 pending; standalone launch not verified. No 0.0.3, presentation, C2/C3 or ENG-003 authorization. [C1 review](../../../docs/reviews/ENG-021-C1_GPT_REVIEW_2026-12-15.md); [C1 evidence](../../../Tests/Code%20Tests/ENG-021-C1/README.md). MDI 0.2% unchanged.
