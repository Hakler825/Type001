# ACPR-005 — C1 presentation engineering evidence reconciliation
Recorded 2026-12-16; Claude review dated 2026-12-15. Owner requested repository testing-results update. Base be535f6545a4004ac095db4cb30753a260f6a7de. Engineering evidence accepted by Claude, NOT owner physical acceptance. No runtime execution by GPT or Claude, no CAR closure, MDI credit, gate grant or new dispatch.

## Provenance and evidence labels
PR #41 source/tests merged bc3ef814885491e11d812de2382abd1251e0e497; PR #42 evidence merged be535f6545a4004ac095db4cb30753a260f6a7de. Tests 74c305bb6fd24a17cfff998a30c8ede307769082; implementation/build source 893a981ae9a4f8b80a51633ee99f0b95c6eb77ff; evidence 7faef20267f736ecd91fb04a145d9cf5c0b5378a. GPT verified PR merge metadata and read pinned evidence files. Claude VERIFIED-BY-ME means direct repository file/diff read; REPORTED means underlying artifact not reproduced/opened; NOT RUN means no execution; SOURCE-READ means inspection only. GPT VERIFIED-BY-GPT means pinned repository data inspected, not test reproduction. Codex AUTOMATED / SIMULATED-INPUT / MODEL are not PHYSICAL. All three presentation runs share one Editor session.

[Engineering evidence](../../Tests/Code%20Tests/ENG-021-C1-PRESENTATION/README.md) · [Uncompleted owner checklist](../../Tests/Code%20Tests/ENG-021-C1-PRESENTATION/Owner-checklist.md)

## Testing results
GPT directly read all six XML files and verified case counts:
| Suite | Pass | Fail | Disposition |
|---|---:|---:|---|
| Baseline | 2 | 7 | Compiled baseline; Codex reports intended missing-feature failures; GPT verified case counts, not failure causality |
| Run1 | 9 | 0 | 403.849 s |
| Run2 | 9 | 0 | 403.938 s |
| Run3 | 9 | 0 | 403.827 s |
| Edit | 6 | 0 | 0.055 s |
| Legacy | 7 | 0 | 185.716 s |

22 distinct final cases (9 new + 13 existing), 40 passing executions across final runs, not 40 distinct tests. No PY-INT-001 tests included. GPT read events.csv: 93 rows, 93 marked matching, largest absolute recorded timing difference 42.6666 ms. This confirms the recorded comparison, not independent replay or validation of every timing tolerance. GPT read pulses.csv: 78 rows; Codex reports 75 default + 3 override pulses. Timing is sampled state per frame (AUTOMATED/MODEL), not rendered-pixel duration. Claude verified contrast.csv values; GPT read CSV but did not inspect source PNGs. Reported actual composited contrasts: white vs green 5.015:1, red 5.622:1, zone 4.811:1; HIT 14.36:1, MISS 7.686:1.

| Requirement | Codex result / limitation |
|---|---|
| T021-14 hit traversal | PASS automated/simulated |
| T021-15 miss traversal and input protection | PASS automated/simulated |
| T021-16 duration | PASS sampled unscaled state, not pixel timing |
| T021-17 readability | PASS rendered-pixel contrast reported |
| T021-18 Escape | PASS Editor virtual input; standalone keyboard INSUFFICIENT EVIDENCE |
| T021-19 parity | PASS recorded logical comparison; 93/93 rows marked match |
| T021-20 final boundary | PASS automated; seam exception exercised |

Codex reports Windows build, complete extraction, menu/Options/audio test/battle/retry/exit through automated interaction, no player log error matches. Desktop keyboard injection did not visibly leave Options or regular battle; buttons used instead. Unknown whether injection or game caused this; no hardware keyboard claim. Audio loopback is signal evidence, not subjective listening. No independent binary reproduction, clean-import certification or release claim.

## Claude findings and GPT disposition
F-1 medium: identical launcher hash cannot distinguish builds. G0 requires verified ZIP SHA-256, optional gameplay DLL, never EXE alone. Fix-only DLL hash outstanding; ask Codex at next authorized engagement, no code changes.
F-2 medium: standalone keyboard insufficient evidence; owner checklist remains unchecked.
F-3 low: flash sampled state, not rendered duration. Classification clarified above.
F-4 low: same-session repeatability, not independent sessions.
F-5 low: #41 owner-merged before evidence attachment; #42 followed. Preserve variance and request owner disposition; no rewrite or NC-21 closure.
F-6 observation: green/red brightness similarity; labels provide non-colour cue. No new palette task.
F-7 none: Python/PowerShell offline evidence tooling accepted.
F-8 informational: Codex reports no weakened assertions; XML totals independently read by GPT, assertion-level equivalence not independently certified.

## Artifact identity / G0 procedure
Presentation ZIP Type001-C1-FixPlusPresentation-Windows-x64.zip, 73,653,849 bytes, SHA-256 4eba24bc10d00cde9e2b1e8424864c36546b6cf7294e49ad4c4d4eb7de67a06d. Gameplay Type001_Data/Managed/Type001.dll SHA-256 f0777bd01687a15143edac2c6cc6753c9935bd156a76eed9b09420a7489e8286. Fix-only ZIP SHA-256 ef035ccfd13d4b01817db0ae96603b9ad261ee4928d858c1fbf90e6c09cb19da. Both launchers SHA-256 7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54. These are Codex-reported hashes; GPT/Claude did not hash the complete local distributions. Claude previously matched one executable copy; that match is not build identity. Owner must verify ZIP and play extracted matching distribution before recording G0 against ZIP hash (optional DLL). No G0 granted here.

No-code follow-up for next authorized Codex engagement: verify preserved fix-only ZIP with Get-FileHash, extract to separate location if needed, calculate SHA-256 of Type001_Data/Managed/Type001.dll, record ZIP and DLL hashes and provenance; preserve original archive, report missing/mismatch, no runtime modifications or new phase dispatch.

## Owner decisions outstanding
Run original owner checklist; accept/hold presentation; record G0 against verified ZIP; decide NC-13 and NC-21 and presentation evidence-before-merge variance. C3 separation pending; C2/C3/ENG-003 held. Prior fix-only physical acceptance is not presentation acceptance. Official progress 0.2%; no CAR, MDI, AGENTS.md or CLAUDE.md changes.
