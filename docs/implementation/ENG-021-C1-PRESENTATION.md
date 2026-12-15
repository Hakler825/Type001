# ENG-021-C1-PRESENTATION — Revision 2 (owner-adopted, GPT amended; dispatch held)

Date: 2026-12-15. Supersedes Revision 1 at main a6bcc761b440e033186ffd15eefed40d7c2c4c7a. Based on Claude's ACPR-004 Revision 2 draft and GPT review, adopted by explicit owner direction. Historical Revision 1 remains in Git history. Claude read-only advisor; owner final authority.

**Owner approves T021-18, T021-19 and T021-20, revised G0 requirement, and adoption of Claude Revision 2 with GPT's six amendments (2026-12-15). T021-14–17, NC-13 functional acceptance, procedural variance and terminal Escape direction remain approved. G0 is not a presentation dispatch prerequisite; owner must record G0 against the new verified hashed artifact before any ENG-003 stage. G0 is not granted now. C3 separation remains pending; existing ENG-003 prerequisites otherwise unchanged. Separate explicit owner dispatch is still required; no runtime work authorized by adoption.**

## 0. One-screen summary for Codex
Do: complete the A-input meter presentation on merged C1 fix-only baseline. Green/red 150 ms feedback, both hit and miss traversal to existing edge, Escape during terminal traversal returns to menu. Produce a second separately hashed Windows build. Stop for owner playtest.
Do not: change scoring, timing, audio clock, opportunity schedule, Battle, Rules or Deck. No C2, C3, S/D/F, rewards, new packages or settings UI.
Read this document, AGENTS.md, Tests/Dev Tests/BUILD_C1_OWNER.md, docs/implementation/ENG-021-C1.md and NC-13/15/21 CAR entries first. Read README and other relevant source, dependencies, tests and required project instructions as necessary; avoid unrelated bulk reading. Use GIT_LFS_SKIP_SMUDGE=1; fetch required assets only. No security changes or tool upgrades.

## 1. Owner decisions
Variance accepted; NC-13 functional correction accepted; T021-14 through T021-20 approved as amended here; terminal Escape enabled; C3 separation pending; original tested-artifact identity not established. No blanket CAR closure. C2/C3/ENG-003 held. MDI 0.2%.

## 2. Gates and dispatch
Separate explicit owner GO after merge required. G0 not required for this presentation dispatch; G0 must be recorded by owner against new verified hashed artifact before any ENG-003 stage. Preserve fix-only distribution unchanged. Verify its local identity/hash and launch where available; report limits, do not misidentify original archive. Claude's initial draft reviewed Revision 1; owner subsequently reported Claude's review of merged Revision 2 with two non-blocking notes, reconciled below. No independent runtime validation or exact-file review of this clarification is claimed. Adopted owner amendments govern; do not infer dispatch from adoption.

## 3. Implementation decisions (D1–D12)
| ID | Requirement |
|---|---|
| D1 | One named 0.15 s default in Stage or nearby small static class, internal test override only. No Options entry or PlayerPrefs. |
| D2 | Start flash on resolution frame (hit input or miss expiry), use visual unscaled clock, never Deck.Time. |
| D3 | Tint only existing meter strip (Box(140,405,1000,72,…), slate) during flash. Prefer deeper green and deeper red from the outset rather than pastel mint/pink, which may fail white-marker contrast. Suggested opaque sRGB starting values #16803C and #C62828 are illustrative, not fixed palette decisions. Verify actual rendered/composited contrast per D5; adjust local tint/colour constants as needed while keeping cues recognizably green/red. No full-screen flash or flashing text. |
| D4 | Default hit zone blue-purple; suggested RGB (0.36, 0.38, 0.92), strip remains slate. Report exact actual RGB and tint. |
| D5 | White marker vs rendered flash tint contrast >=3:1; existing HIT/MISS text vs background >=4.5:1. Compute actual composited colors using relative luminance; reduce tint or choose appropriate local constant to satisfy both readability and recognizable green/red. Report values. |
| D6 | Keep existing HIT/MISS strings, size, position and 1.45 s display window; no reliance on colour alone. |
| D7 | Hit and miss continue at existing speed from current position to right edge at target +1.875 s. Normally show one frame at edge then reset. No scoring or clock change. |
| D8 | Drop 11→12 gap 3.75 s has zero slack. At collision of old edge and next approach, next approach takes precedence: old marker reaches logical edge, next marker shown on first eligible frame, never draw two or delay the next approach to hold the old marker. This is the sole ordinary edge-hold exception; document frame samples and no lost input opportunity. |
| D9 | Last traversal finishes about 88.125 s, before 90 s end; Victory/Draw/Defeat unchanged. |
| D10 | Terminal Escape calls existing Back() ahead of TerminalLock, returns to main menu; A/Enter/mouse remain locked. Use minimal Stage.Update ordering change, verify existing navigation/cleanup and STOP if wider modification required. No double fade/load. |
| D11 | Logical scoring parity hard gate, T021-19. |
| D12 | Evidence Tests/Code Tests/ENG-021-C1-PRESENTATION/; unique new archive filename, on-screen 0.0.2 remains C3. |

## 4. Scope
In: Stage/Panel presentation and terminal Escape, associated tests, documentation and build. Unchanged: 50/50, +5/−10, ±150 ms window, 12 drops, 90 s, 128 BPM, marker speed, schedule, DSP clock, outcomes, menu/options/retry/audio and 13 existing tests. Out: C2 timing/latency/telemetry/NC-15, C3 identity/assets, S/D/F, rewards, campaign/gear/composer, production scoring, new music/settings/packages, runtime logging. STOP if broader changes required.

## 5. Acceptance and process
Commit 1 tests: compile and run against fix-only baseline, record intended red failures; parity or other unchanged-behavior cases may already pass, record accurately. Do not manufacture red or merge before evidence. Commit 2 implementation, green. Commit 3 evidence and notes. Three consecutive new-suite runs on final tree; report each separately (not independent checkouts unless actually done). Attach evidence before merge; preserve distinct commits (merge commit or rebase, not squash). Commit attribution: Authored by Codex under ENG-021-C1-PRESENTATION. No self-merge. Read-only flash state/position accessors permitted, disclose; internal duration test override only, no runtime logs/disk writes.

| ID | Owner-approved acceptance requirement |
|---|---|
| T021-14 | Valid hit +5 once, recognizable green flash once, reaches edge then resets, subject only to D8. |
| T021-15 | Miss −10 once, recognizable red flash once, full traversal; expired/held/repeated input no extra score or flash. D8 applies. |
| T021-16 | Default 150 ms measured at 30/60 FPS, 144 if supported, vsync off; per-frame active duration at least 150 ms and <=150 ms + one measured frame interval. Report quantization and clock; independent of scoring/traversal, no full-screen flash. |
| T021-17 | Existing HIT/MISS label present on each resolution, D5 contrast reported, no colour-only reliance. |
| T021-18 | Escape early, near edge, on edge frame, same frame as A/Enter, and on Defeat screen. During terminal traversal only Escape exits; A/Enter/mouse cannot score, retry or navigate. Repeated Escapes cause one return/load, no double fade/exception. New battle 50/50, timeline zero, no stale callback/audio/marker, options unchanged. Without Escape terminal edge then Defeat as baseline. Preserve original evidence of any superseded Escape-lock assertion, replace only that assertion with equivalent scoring/input-lock coverage. |
| T021-19 | Identical scripted inputs on fix-only vs presentation: valid hit, miss, five consecutive misses (baseline defeat about 37.65 s), repeated presses, late press, attempted retry during traversal. Compare logical resolution index/order, hit/miss, score delta, dominance and outcome; require exact event parity. Compare resolution times relative to same DSP schedule, allow documented frame sampling quantization only, no altered opportunity/window or unexplained differences. Attempted retry during traversal must remain ineffective where baseline locks it; do not add new retry navigation. Test actual retry after result separately. Escape is deliberate navigation exception, excluded from identical-no-Escape parity comparison and tested in T021-18. STOP on real scoring divergence. |
| T021-20 | Hit drop 11 then verify drop 12 approach D8; test hit and miss on drop 12, finish before 90 s, outcomes unaffected. Capture edge boundary and next eligible frame, no hidden/skipped approach or extra marker. |
| Regression | All 13 existing distinct tests preserved and reported separately from new cases; PY-INT-001 excluded. Explicitly document any owner-approved Escape assertion supersession. |

Test labels AUTOMATED, SIMULATED-INPUT, MODEL, SOURCE-READ, PHYSICAL; only owner play is PHYSICAL. Codex standalone launch is engineering execution, not owner physical acceptance.

## 6. Measurement and evidence
Matched before/after ordinary hit, miss, terminal captures cropped to game, compact GIF/PNG strips; last-gap and Escape evidence. Record target/achieved 30/60/144 if supported, vsync, measured flash and actual contrast. Verify menu/options/retry/outcomes/audio operation, Console or BLOCKED reason, actual standalone launch. Owner says audio worked; the recording was not used as audio acceptance evidence. Report clean-import status as found, no reproducibility claim. Optional separately authorized nonblocking original red/green repeat and matched standalone performance comparison; do not delay this assignment for them.

## 7. Build and hashing
Separate fix-plus-presentation Windows x64 distribution; PowerShell Get-FileHash SHA-256, Python second check if available. Record archive/exe hashes, file count, source SHA, Unity version. Preserve fix-only. Python optional offline, never blocks C1; no runtime dependency. Report provenance privately where identifying paths involved.

## 8. Public hygiene
No private recording, personal paths, credentials, large binaries or Windows usernames in public files; crop captures. Scan changed files before PR, report commands/results. Skip automatic large LFS archive download.

## 9. Resource discipline
Read targeted instructions and relevant code/tests/dependencies as necessary. Write logs/test output to files, summarize XML with script (Python optional), avoid pasting full XML or long logs (about 60 lines maximum where practical). Batch tests, reuse builds where valid. Stop after two failed attempts at same step; report. One-page summary plus evidence paths.

## 10. Stop conditions
STOP for needed Battle/Rules/Deck change, true T021-19 divergence, unapproved ProjectSettings/scene/package changes (exclude incidental reserialization), unresolved licensing/import blocker, new code Console errors, contrast/colour requirements unattainable, unexpected hit during prior traversal or two failures at same step. Ordinary recoverable Editor prompts may be handled using existing authorized workflow; record action, no security weakening, upgrades, licensing circumvention or scope expansion.

## 11. Report and stop
One row per T021-14–20, regression totals, three run results, flash/contrast/FPS, build hashes, actual launch, Console, hygiene scan, diff stat and per-file justification: PASS/FAIL/BLOCKED/INSUFFICIENT EVIDENCE, evidence path and SHA, result and limitation. Stop for owner physical comparison and G0 decision. No C2/C3/ENG-003, 0.0.3 label, CAR closure or MDI change.

## 12. Adoption notes
Claude draft D1–D12 and tests retained with six GPT amendments: recognizable green/red; D8 deterministic zero-slack precedence; logical parity with documented frame quantization; retry baseline behavior; necessary source/dependency reading; recoverable prompts distinguished from blockers. Owner explicitly approved T021-18–20 and revised G0 gate and these amendments. No runtime verification of suggested constants or Back/Navigate internals; Codex must inspect and test. Original Claude draft not represented as final exact-file review. Dispatch remains separate.

### Suggested owner dispatch (not issued)
Dispatch ENG-021-C1-PRESENTATION Revision 2 (owner-adopted, GPT amended) from merged main. Follow sections 0–11. Compile and run tests on baseline before implementation. Deliver report and separately hashed build, then stop. No C2, C3 or ENG-003.

## ACPR-004 follow-up — non-blocking clarifications (2026-12-15)
Owner supplied Claude's review of merged Revision 2 at 903de56fcc75f21c88df09c9293e15bebdbca196: (1) prefer deeper green/red to pastel mint/pink, verify actual rendered white-marker contrast >=3:1 and label contrast >=4.5:1; illustrative starting colors #16803C and #C62828, not mandated final palette. (2) Owner confirms in-game audio worked; recording was not used as audio acceptance evidence. Claude reported measuring a quiet beat-pulsing signal; GPT has not independently verified that measurement here. Subjective audio quality and balance remain unverified. Both notes accepted and addressed in the [canonical Revision 2 work order](../../docs/implementation/ENG-021-C1-PRESENTATION.md). No new tests, scope changes or further administrative review requirement introduced; separate owner dispatch remains required. No G0 grant, C3 separation, runtime changes, CAR closure or MDI change.
