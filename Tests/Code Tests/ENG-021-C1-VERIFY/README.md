# ENG-021-C1-VERIFY • Standalone acceptance evidence

16 December 2026 · Type001 · SinMage Studios · AO-004 / ACPR-005

| Engineering test | Result | Evidence |
|---|---|---|
| T021-21 | **PASS** | VERIFIED and AUTOMATED artifact checks, one presentation launch and observed exit |
| T021-23 | **INSUFFICIENT EVIDENCE** | SIMULATED-INPUT, initial investigation and owner-authorized retest, key delivery unconfirmed |

Two cases in scope. T021-21 includes the launch under A3. No prior executions or acceptance procedures enter these totals. Owner acceptance remains pending.

## T021-21 • Distribution identity

GitHub main at execution was `bc255c30dd95b69c78c1324a8142595dcff3be3c`. Local Git fetch could not resolve the host. I refreshed main through the GitHub connector and read the records at that revision. Routine Git retrieval used `GIT_LFS_SKIP_SMUDGE=1`.

### Fix only

`Type001-C1-FixOnly-Windows-x64.zip` · 73,653,683 bytes · 213 files

| Object | Calculated SHA-256 |
|---|---|
| ZIP | `ef035ccfd13d4b01817db0ae96603b9ad261ee4928d858c1fbf90e6c09cb19da` |
| Type001.exe | `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54` |
| Type001_Data/Managed/Type001.dll | `529d4c477cf1c05c89e818a8e08c63851420d44256904dab527fe6dc44deb4a0` |

[Recorded manifest](https://github.com/Hakler825/Type001/blob/bc255c30dd95b69c78c1324a8142595dcff3be3c/Tests/Code%20Tests/ENG-021-C1/manifest.json) · 213/213 matched by relative path, size and SHA-256. No missing, additional or mismatched files.

### Presentation

`Type001-C1-FixPlusPresentation-Windows-x64.zip` · 73,653,849 bytes · 213 files

| Object | Calculated SHA-256 |
|---|---|
| ZIP | `4eba24bc10d00cde9e2b1e8424864c36546b6cf7294e49ad4c4d4eb7de67a06d` |
| Type001.exe | `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54` |
| Type001_Data/Managed/Type001.dll | `f0777bd01687a15143edac2c6cc6753c9935bd156a76eed9b09420a7489e8286` |

[Recorded manifest](https://github.com/Hakler825/Type001/blob/bc255c30dd95b69c78c1324a8142595dcff3be3c/Tests/Code%20Tests/ENG-021-C1-PRESENTATION/manifest.json) · 213/213 matched by relative path, size and SHA-256. No missing, additional or mismatched files.

Both preserved archives matched the reference sizes and hashes. PowerShell `Get-FileHash -Algorithm SHA256` checked the ZIPs and every file after separate fresh extractions with .NET ZipFile.ExtractToDirectory. Offline CPython 3.12.10 with `-IB` and `hashlib.file_digest` agreed on both ZIPs and all 426 files. I compared each distribution with its local and pinned repository manifest. Neither archive was changed.

Both gameplay assemblies are 22,528 bytes and have different digests. The fix-only digest outstanding in the assignment was independently calculated and corroborated by the existing manifest. Both launchers are identical by hash (F-1). Use the presentation ZIP hash for acceptance. These local measurements are VERIFIED by Codex and REPORTED to reviewers until independently reproduced.

### Presentation provenance

The [build record](https://github.com/Hakler825/Type001/blob/bc255c30dd95b69c78c1324a8142595dcff3be3c/Tests/Code%20Tests/ENG-021-C1-PRESENTATION/README.md) associates [implementation commit 893a981](https://github.com/Hakler825/Type001/commit/893a981ae9a4f8b80a51633ee99f0b95c6eb77ff) with the presentation ZIP and gameplay DLL hashes above. I verified the commit exists and matched the extracted assembly against the manifest. The source link comes from the build record. This establishes documentary traceability without a rebuild or independent build attestation.

### Single standalone session

- Windows Home 26H2 build 26300.10251. One primary display, 1920 × 1080 at 144 Hz, logical desktop 1536 × 864. Refresh rate does not measure player FPS. One active Windows audio render endpoint was available. Audible playback was not assessed.
- Launched the freshly extracted presentation player once. I matched its window executable and the log's managed directory to that extraction. The actual path stays private. I activated the player, observed Development Build 0.0.2 and selected Testing Battle by mouse.
- After the investigation below, the player reached Defeat. Mouse selection of Return to Main Menu followed by Exit Game closed the window. The log recorded input thread exit and shutdown. No process exit code was captured.
- Existing Player.log showed Unity 6000.7.0f1, Direct3D 12 and Windows.Gaming.Input initialization. D3D12 failed to query the info queue interface (0x80004002). Shutdown included two ComputeBuffer garbage-collection disposal messages and two unreleased non-evictable D3D12 resources of 4,096 bytes each. No managed exception or blocking launch failure appeared. These diagnostics remain unexplained. The log did not establish individual key delivery.

## T021-23 • One simulated keyboard attempt

The previous record describes direct desktop key injection into the player with no visible Escape response. In the same session as T021-21 I used automated mouse clicks on the built-in Windows On-Screen Keyboard instead. Each control was targeted once. Times are approximate wall time from selecting Testing Battle, without synchronization to the audio clock.

| Control | Observation |
|---|---|
| A, +15.5 s | The next capture showed the marker in the blue-purple zone. The keyboard covered the upper HUD. No confirmed HIT or +5 response. |
| Escape, +24.0 s | Battle remained visible. No confirmed return to menu from Escape. The later menu return was by mouse. |

The player pane reported focus at sampled points, but the keyboard appeared active and the marker stayed in the same position across captures. After explicitly reactivating the player, I observed progression and a red MISS −10. That outcome cannot be attributed to A. Attempts to dismiss the overlay by mouse also left it visible. Continuous foreground focus, key delivery and in-window timing are unresolved. The original session ended without further injection. F-2 remains inconclusive and non-blocking. No physical keyboard defect is established.

### Owner-authorized T021-23 retest • 16 December 2026

**SIMULATED-INPUT · INSUFFICIENT EVIDENCE.** The owner requested a follow-up after the original investigation. This adds one standalone session to the same case. The launcher and gameplay DLL SHA-256 values were rechecked against the presentation values above before launch. No overlay covered the HUD. The activated player pane reported focus in each sampled frame.

I selected Testing Battle by mouse and used Sky `press_key` directly on the player window once per key. Times below are elapsed wall seconds from the mouse request. Capture times indicate when observations returned.

| Seconds | Evidence |
|---|---|
| 1.285 | Baseline showed 50% / 50% and the next drop in 6.9 seconds. |
| 15.585 | Requested A targeting the second drop. At 16.019 and 16.476 the HUD showed MISS −10 and 30% / 70%. No HIT or +5 appeared. |
| 20.442 | Requested Escape during battle. At 20.783 and 21.809 the battle remained visible, with the timer advancing from 01:10 to 01:09 and the next drop countdown from 2.4 to 1.4 seconds. |
| 41.261 | Defeat was visible. I used the mouse to return to the menu and exit. The player window closed. |

Four local game-window captures preserve the baseline, first post-A observation and both post-Escape observations. Player.log recorded Windows.Gaming.Input initialization and shutdown without a per-key receipt. The advancing timer rules out a frozen display across the Escape samples. A missed drop can occur without input. The request time cannot establish delivery inside the ±150 ms audio window. Neither expected response was demonstrated. Physical A and Escape still require owner testing.

## Acceptance handoff

- **Owner PHYSICAL acceptance remains pending.** Before play, record the exact presentation ZIP hash using `Get-FileHash -Algorithm SHA256 -LiteralPath ".\Type001-C1-FixPlusPresentation-Windows-x64.zip"`. It must match the presentation ZIP above. Resolve any mismatch before accepting results. Verify hardware A and Escape and complete the unchanged [owner checklist](https://github.com/Hakler825/Type001/blob/bc255c30dd95b69c78c1324a8142595dcff3be3c/Tests/Code%20Tests/ENG-021-C1-PRESENTATION/Owner-checklist.md).
- **Administrative reconciliation remains pending.** The owner must explicitly disposition F-5 (implementation PR #41 merged before evidence PR #42). GPT, Claude and the owner still need to reconcile the findings and physical results. Any G0 decision must be fresh and tied to the verified presentation ZIP. No NC-13 or NC-21 disposition is made here.
- Prior flash evidence remains sampled state (F-3), and repeatability remains limited to one Editor session (F-4). No brightness changes (F-6). Hashing stayed offline (F-7). Existing assertions and evidence remain intact (F-8). No Editor operation, regression rerun, rebuild, repair, metrics update or next-stage work occurred.

Authored by Codex under ENG-021-C1-VERIFY.

GPT documentation note (2026-12-16): [Lead Designer playtest feedback](Lead-Designer-Playtest-2026-12-16.md) is owner-sourced PHYSICAL feedback, not Codex engineering evidence or an additional test pass.
