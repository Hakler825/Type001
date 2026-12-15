# ENG-021-C1 · NC-13 fix-only review

Owner decision pending. No G0, completion credit, C2, presentation or ENG-003 work.

## Source and failure history

- Original main c4e37e3568c415ea118a9b7eb916dba62ded0466. SIMULATED-INPUT on matching runtime sources before editing. First target 7.500 s, 50 at 7.430 s and 40 at 7.793 s. Second target 15.000 s, 40 at 14.897 s and 45 at 15.089 s. Both markers reset early. See local C1-Original/events.txt and Game view frames.
- #28 3079c1767df4ff836593ba81822ae194fa8fcea9 extracted the existing meter calculation and exposed Stage.MeterX for read-only testing. AUTOMATED compilation failed CS0103 in MissTraversalTests.cs lines 95 and 138. This SHA has no valid red result. The PR was merged before verification.
- #29 3584ebc2f06485d87cf4c7a71bf93461feb2be7b qualified System.FormattableString at those two sites only. Clean Git checkout, tree bdf966b9eb2eb0fa0d346dc9829ff8f8e55c0366, identical to merged main dfc671cbf3d38a22cf44eaaf258fc1907918a765. Unity reused its in-progress import, with locally rendered and verified WAVs. No claim of independent clean import. Two pre-existing CS0618 warnings in PlaybackTests and SceneTests.
- Deviation for review. The original test commit required a separate test-only repair. The corrected tree is the unfixed baseline. Three cases per PlayMode suite share one checkout and Editor session.

## Reproduction

Unity 6000.7.0f1, Windows. Use the existing WAV renderer and verify the resources first. In Unity/Prototype002 create TestResults/C1 and write one selection to request.txt there with a clean scene and the Editor idle. The Editor-only driver accepts miss (three cases), edit (existing EditMode) and full (all PlayMode). Archive XML, CSV and Game frames before reusing a selection. Tests request vSyncCount 0 and restore settings. No player diagnostic switch. Run audit.py with the evidence directory as its argument. Each run belongs in its own child folder. Python is optional for Unity execution.

## Verified results · Codex · 2026-12-15

AUTOMATED Unity Test Runner with SIMULATED-INPUT for live keyboard cases. No physical input or owner sign-off. Raw XML and game-only PNGs kept locally. Public XML replaces absolute project prefixes and normalizes line endings. summary.json records original XML hashes. EditCleanup is an extra attempt, excluded from the totals.

| Check | Observed | Result |
|---|---|---|
| Unfixed miss | 3/3 assertions fail specifically on NC-13, 31.516 s. One penalty, then immediate reset to x=140. | Expected red on corrected tree |
| Fixed miss | 3/3 cross center after expiry, reach x=1140, reset to 140 on following frame, stay at 40 through late/held/repeated A | Pass |
| Terminal miss | At 37.65933 s, index 5 and 0% Defeat. A and Enter cannot score or navigate. Deck timestamp jumps during fade. Frame 4595 at x=1140, frame 4596 Defeat UI. | Pass |
| Existing PlayMode | FullTimeline, Walkthrough, ScheduledPairAndReset 3/3. Including 4 new tests, 7/7 in 185.813 s. | Pass |
| Existing EditMode | MODEL 6/6 in isolated rerun, 0.041 s. Prior 6/6 XML followed by Invalid SceneManagerSetup restoring an already removed InitTestScene when queued behind PlayMode. Wait for cleanup between runs. | Pass on rerun |

T021-01/02/03/04/09/13 coverage includes hit +5, miss −10, terminal lock, expired and repeated input, retry, menu, options, speaker probes, paired playback and victory. SIMULATED-INPUT Walkthrough hit at DSP 7.494 s, 50 → 55 → 45. MODEL fast-forward of Walkthrough endings and ScheduledPairAndReset is separate from the live terminal test. FullTimeline reached 100, sample skew max 1024, peak 0.29231. Speaker probe peaks L/R 0.27818/0, 0/0.27818, 0.27818/0.27818. No listening claim.

| Requested FPS, vsync off | Red measured | Green measured | Green edge → reset, seconds relative to target |
|---|---:|---:|---|
| 30 | 29.85 | 28.67 | 1.898 → 1.931 |
| 60 | 59.93 | 59.92 | 1.888 → 1.905 |
| 144 | 124.21 | 98.18 | 1.898 → 1.905 |
| Terminal 60 | — | 58.84 | 1.884 → 1.901 |

Rates are observation interval averages. Sustained 144 not established. Same first drop, default rules and late keyboard sequence on both sides. Read the GIF strips top to bottom in ascending filename order. Each is a palette-reduced meter crop of every consecutive captured frame, up to 20 per page. Red 80 frames, green 75, terminal 157. No numbering gaps. See full game images and lossless PNG strips locally. Timing comes from CSV, not strip spacing.

## Implementation and review

Battle.Resolve advances the scoring index. Panel previously followed Next immediately on a miss. Stage now retains the missed target for drawing only. Normal traversal samples Deck.Time. At terminal expiry Battle sets Defeat and Stage locks input and starts the existing fade. Only the terminal marker uses unscaled elapsed time anchored at the resolution timestamp. Same speed and clamped right edge, then feedback on the following frame. Timer still follows Deck and can show 00:00 during the fade. Existing hit reset and feedback stay as-is. No changes to Deck, Battle, rules, scenes, packages, identity or timer logic in the PR.

PHYSICAL pending. Owner should confirm ordinary miss travel, late input, fifth consecutive miss through fade, retry, hit and menu/audio on the packaged player. No progression until owner GO.

## Windows x64 delivery

AUTOMATED Unity Type001/Build Windows with the existing build command and scenes. Build Finished, Result Success, errors=0. Runtime sources byte-matched the proposed Stage.cs and Panel.cs. Unity reserialized DefaultVolumeProfile, UniversalRP, UniversalRenderPipelineGlobalSettings, GraphicsSettings, MultiplayerManager and ProjectSettings in the disposable checkout during the build. Those changes are excluded from source. Reproducible binary equivalence is unverified.

- Type001-C1-FixOnly-Windows-x64.zip · 73,653,683 bytes · SHA-256 ef035ccfd13d4b01817db0ae96603b9ad261ee4928d858c1fbf90e6c09cb19da
- Type001.exe · SHA-256 7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54

AUTOMATED CPython 3.12.10 from the uv-managed PY-INT-001 environment. Interpreter SHA-256 f41189ee84825ffeea37fcea2dd7d3004fafa86458ce4f1243a4be59dc611907. Exact private path in local interpreter-private.txt. Commands with the same interpreter from the verification checkout, exit 0 for audit and package. PowerShell Get-FileHash matched both Python hashes. A subsequent Git status diagnostic emitted a line-ending warning after packaging. No hash failure. PowerShell script-file execution was disabled, so frame crops used inline .NET commands with policy unchanged.

    python -IB audit.py <evidence-root>
    python -IB package.py Build/Windows <evidence-root>
    Get-FileHash -Algorithm SHA256 <zip>,<exe>

Package verification checked all 213 archive entries against distribution file sizes and hashes. Local evidence under outputs/C1 includes the ZIP, manifest.json, hash-python.txt, hash-powershell.txt, initial-edit-cleanup.log, compile-failure.txt, C1-Original, Red, Green, EditCleanup, summary.json and interpreter-private.txt. Extract the whole ZIP before launching Type001.exe. Standalone launch and physical playtest remain unverified. Public evidence excludes personal paths and distribution binaries.
