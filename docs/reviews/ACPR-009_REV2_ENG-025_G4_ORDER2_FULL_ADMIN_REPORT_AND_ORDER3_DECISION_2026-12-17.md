# ACPR-009 rev 2 — ENG-025 G4 and Order 2: full Admin report and Order 3 decision (for GPT)

Date 2026-12-17, written about 09:30 America/Toronto. Author: Claude, Project Administrator (read-only; reviews and recommends, never commits or merges). Suggested path `docs/reviews/`. **Supersedes** the shorter `ACPR-009_ENG-025_G4_AND_ORDER2_ADMIN_REVIEW_2026-12-17.md` sent earlier today; where they differ, this file governs.

**Labels.** VERIFIED-BY-ME = recomputed by Claude from supplied files or the GitHub connector. SOURCE-READ = I read the text or diff. REPORTED = a Codex, GPT or owner statement I could not check. MODEL = my reasoning from data. INSUFFICIENT EVIDENCE / NOT RUN as stated. Run classes: PHYSICAL (owner play only), SIMULATED-INPUT, AUTOMATED, MODEL. Claude ran no Unity and no gameplay, and heard no audio. Nothing here is acceptance, G0, CAR closure, MDI credit or an owner decision.

## 1. Bottom line
1. **Order 3: NOT YET. Do not dispatch it now.** Its own preconditions are unmet (section 8.1): no owner physical acceptance, G0 HELD, no separate GO, `slice2` push not authorized. It is structurally sound against the FINAL order and RO-1 G5–G7, but needs the corrections in section 8.3 before it is sent.
2. **Course: hold, do not abandon.** Recommended sequence: (a) owner physical test of the 0.0.25 ZIP; (b) owner disposition of the exact-edge finding F-1 and the one red test F-3; (c) GPT revises Order 3 and prepares the S-lane checklist; (d) owner G0 decision; (e) owner GO plus push authority; (f) dispatch in gate-sized pieces (3A, 3B, 3C).
3. **Slice 1 candidate 0.0.25 is verified as a deliverable** (hash, manifest, tag text) and is **ready for the owner's physical test.** It is not accepted, and G0 stays HELD.
4. **Order 2 did not reproduce the owner's inside-box miss.** It found one real, tiny numeric edge case (F-1) and a frame-timing explanation that fits an inside-box miss (F-2, MODEL). Admin view: F-1 is LOW and not a Slice 1 acceptance blocker. Codex recommends HOLD of the A+S route pending a separately scoped repair review. The owner decides.
5. **PR #59 merged Slice 1 into `main` already.** That satisfies GD-5's first condition only. It is not G0.

## 2. Repo state when checked (VERIFIED-BY-ME, GitHub connector, about 09:05 Toronto)
| Item | State |
|---|---|
| `main` head | `4d9d7cc` (PR #60 merge, 14:00:17Z = 09:00 Toronto) |
| PR #59 `eng-025/slice1` to `main` | Merged by the owner 13:25:04Z (08:25 Toronto), 12 s after opening. Merge commit `0b993fc`. Head `168dd22`. 2 commits, 19 files, +2500/-20. Merged before this review (FINAL §7 asks for Claude's review first; owner holds merge authority; no objection found). |
| `99a1b06` | Test-only, `Slice1PresentationTests.cs`, +54/-20. Published form of local `cfc1aab`. |
| `168dd22` | 18 G3 evidence files, +2,446. Published form of local `fcbf83c`. The candidate ZIP was built from this commit. |
| `fae3f11` on `eng-025/slice1` (13:50:51Z = 08:50 Toronto) | Adds `Tests/Code Tests/ENG-025/Slice1/Order2/README.md` (80 lines). Its blob hash equals the uploaded `Report.md`, so it is byte-identical. **Not on `main`. No open PR.** |
| Open PRs | None. |
| Local vs remote (REPORTED) | Codex's local `cfc1aab`/`fcbf83c` have different SHAs from the published commits but the same trees. Codex says its local branch is divergent and must not be pushed over the remote. |

## 3. Evidence reviewed
G4 report, Order 2 report, T1 and T1-R protocols, both evidence ZIPs (G4: 64 files; Order 2: 75 files), candidate ZIP, manifest, hashes, owner checklist, Orders 1, 2 and 3, the FINAL order and RO-1 rev 4, and the published commits above.

| Check | Result | Label |
|---|---|---|
| Candidate `Type001-0.0.25-S1-Candidate-Windows-x64.zip` | 72,710,668 bytes; SHA-256 `1586f975a0bdd37289ca40202c9e6770fce424edf466c50947e7e814a8d99563`; matches hashes.txt, manifest and both reports | VERIFIED-BY-ME |
| Manifest | 213 files in ZIP and manifest; 0 mismatched, 0 extra, 0 missing (size and SHA-256 each). EXE `7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54` and DLL `d00c3547384c584c4c1c8ef5bb11368a1f85edad35cfca825ec4d6f65686aa78` match | VERIFIED-BY-ME |
| Gameplay DLL strings | "SLICE 1 CANDIDATE", "Development Build 0.0.2", "PRESS  A", "FINAL BARS" present; "NEXT DROP" absent | VERIFIED-BY-ME |
| T1 and T1-R | SHA-256 `788f0b9be38d60ad50ae4a4633dac3bf76f289e9564481a7c67cb33f682c1ee8` (T1) and `5cd68f750868e7b5d0b10de1c1c1efff2835a852f976ac1665cad6277a5efadf` (T1-R) match the reports; T1.diff touches two scratch test files only | VERIFIED-BY-ME |
| Evidence ZIP inventories | Both verify clean; privacy scan (paths, e-mail, tokens, machine names, key words) clean on both | VERIFIED-BY-ME |
| Order 2 counts | 108 opportunities, 18 skipped, 90 presses = 55 hit + 16 early miss + 19 late expiry; 14 already expired before the first observed A; every bin had 5 or more samples and all five phases 0-4; 18 cases | VERIFIED-BY-ME |
| Order 2 model | 198/198 pass (66 each for drops 1, 12, 5) | VERIFIED-BY-ME |
| Order 2 rate table | Frames, FPS, repeat counts and percentages reproduce from rates.csv | VERIFIED-BY-ME |
| G4 supplement table | Recomputed from the CSVs; matches (30: 1,118 frames, 29.48 FPS; 144: 5,020 frames, 132.49 FPS) | VERIFIED-BY-ME |
| G4 regression | XML totals 12+15+18+9+7 = 61 executions; 60 pass, 1 fail; 48 of 49 distinct pass | VERIFIED-BY-ME |
| Canary | canary.csv has the header plus one row with unscaledDeltaTime; deliberate failure is red in the scratch XML | VERIFIED-BY-ME |
| 4:3 captures (1024x768) | Tag visible; no clipping, overlap or off-screen controls; no NEXT DROP | VERIFIED-BY-ME (sampled; other images not individually inspected) |
| Candidate build conditions, tree equality, extractions, launches | As Codex states | REPORTED |

## 4. Order 1 / G4 facts
- **Timing (REPORTED):** 07:46 to 08:16 Toronto, about 30 minutes wall time. No usage meter, so no window % or credit is claimed.
- **Publish:** Codex pushed to `eng-025/slice1` by GitHub connector, fast-forward, no force, no PR, no merge. Privacy scan clean per commit and combined (REPORTED).
- **Build (REPORTED):** Unity 6000.7.0f1, `PrototypeBuild.Build`, StandaloneWindows64, Mono, Succeeded with 0 errors, from a fresh archive of the published `Unity/Prototype002` subtree. The shell batch attempt stopped at Unity licensing (exit 199), so the build ran through the Unity Hub Editor. **Unity then rewrote six settings files** (volume overrides, URP prefiltering and render settings, graphics defaults, multiplayer stripping, preloaded assets). They are build by-products, not committed. The diff stayed local because a scan flagged an empty platform secret field. Whether the build ran with the rewritten values is not stated.
- **Standalone (REPORTED, SIMULATED-INPUT):** three fresh extractions matched 213/213; each launched and exited; tag visible. Captures at 1536x864. No clipping or overlap in sampled menu, Options, battle and defeat views.
- **Regression (AUTOMATED):** `s1edit` 12/12, `s1play` 15/15, `edit` 18/18, `presentation` 9/9, `legacy` 6/7. All 49 expected cases present. The single red: `Type001.Tests.PlaybackTests.Walkthrough` (`PlaybackTests.cs` line 117), message "Expected: 55 / But was: 40". Log: the test's first A went in at DSP 7.7500; the first target is 7.5 s and the window ends at 7.65 s. G3 logged 7.4940. The step yields for a screenshot at 7.39 s, so the stall was about 360 ms. Codex states Unity builds and standalone checks overlapped some Editor tests. No rerun, no changes (correct under the freeze rule).
- **Supplement (AUTOMATED, scratch, not in 61):** right-half expiry samples 23 at 30 target, 101 at 144; 0 Open/position disagreements; 144 target reached 132.49 FPS with six intervals over 475 ms (cause undetermined).
- **Visual:** three distinct aspect ratios seen across G4 captures: 16:9 (1536x864 standalone), about 2.24:1 (846x377 Editor), 4:3 (1024x768 Editor). The two non-16:9 ratios are Editor only.
- **Codex gate disposition: HOLD.** Reasons: regression red; FINAL order and ledger section A were not attached to Codex ("exact FINAL packaging compliance cannot be certified"); standalone keyboard insufficient.

## 5. Order 2 facts
- **Timing (REPORTED):** from 08:18 Toronto, about 32 minutes wall time, of which 24.4 minutes was the PlayMode selection (XML duration 1,467 s). Pin `168dd22`, tree `455571a8a947b7d7517df855799c40bdfeb66ede` (tree REPORTED). The candidate was not rebuilt.
- **MODEL:** 13/13 EditMode (12 existing + 1 sweep), 198/198 probes. Earliest and latest open doubles: drop 1 `7.3500000000000005` / `7.6499999999999995`; drop 12 `86.100000000000009` / `86.399999999999991`; drop 5 `37.35` / `37.65`. Nominal -150/+150 ms: drops 1 and 12 early miss / pending expiry; drop 5 hit / hit.
- **Frame sweep (AUTOMATED / SIMULATED-INPUT, Editor, Game view 1024x768, display 144.063 Hz reported by Unity):** rows per rate are 30: 5/7/6/5/7 (early outside, left inside, center, right inside, late outside), 6 no press; 60: 5/7/6/6/6, 6 no press; 144: 6/6/6/6/6, 6 no press. Hits 55; max hit offset +147.333 ms, min -146.0 ms; no hit outside the window and no open-at-press fresh press missed.
- **Rates:** 30: 8,167 frames, 29.962 FPS, DSP repeats 2.44 %; 60: 16,247, 59.661 FPS, 22.00 %; 144: 38,923, 143.129 FPS, 67.31 %. Max frame 87.9, 254.0 and 53.6 ms. Sustained 144 FPS is **unverified**.
- **Standalone (SIMULATED-INPUT, INSUFFICIENT EVIDENCE):** five timed A requests, all followed by -10 each (50 to 10), Escape never returned to the menu, defeat at +42.7 s. No proof keys reached the player.
- **Owner PHYSICAL:** NOT RUN. The owner's earlier report lacks drop, side, held-key state and recurrence.

## 6. Admin findings
- **F-1 Exact-edge numerics. LOW. Real, reproducible, not the owner's miss.** On drop 4 the DSP clock read 30.150000000000091 s (9.2e-14 s past +150 ms). Expiry is strict (`time > target + 0.15`), so the drop expired (-10) while the float marker read x=680, the right edge. Frames 14083 (60 target) and 43065 (144 target); one had a late A and one had none. T1-R reproduced it deterministically 3 times: at 7.35 a fresh A gives x=600, Open false, 50 to 40; at 30.150000000000091 gives x=680 and 65 to 55 with or without A; at 30.149999 x=679.999756 and A gives 70. The code does what it was specified to do; the specification is "nominal inclusive" but the arithmetic is double precision, so a sample within about 1e-13 s of a boundary is ruled by rounding. A one-ulp "pending" band also exists where a press is neither a hit nor expired and is ignored.
  - **Why only drop 4, only here (VERIFIED-BY-ME arithmetic on the supplied traces):** every DSP sample in the traces lies on a grid of 1024/48000 s steps with a 6 ms phase (residual about 1e-11 of a step across 1,367 to 6,480 samples per file). Among all 24 window edges in the match (12 targets, two edges), the only edge exactly on that grid is drop 4's +150 ms (grid step 1413). So the harness lands on it every time. Whether the owner's machine has the same phase is **NOT MEASURED**; if it does not, no sample would hit an edge exactly.
  - **Options (owner decides; none authorized):** (a) record as a known limitation and carry to C2; (b) later compare in integer samples or ticks (no epsilon, no tolerance change). Option (b) changes the executable: new ZIP, new physical test, new G0.
- **F-2 Frame crossing. MODEL; the likeliest explanation for an inside-box right-side miss; unconfirmed.** Example at 30 FPS (O2F030_5 drop 5): frame 9320 read 37.638 s, x=676.8, Open true, with A queued after Update; the next frame read 37.680667 s, x=688.178, expired, 55 to 45. A press is judged on the next frame, so a press seen inside the box near the right edge can be judged after expiry, while left-edge presses are judged later and so more favorably. With the clock repeating on 67 % of frames at 144 FPS, logic time advances in about 21 ms steps. This is the baseline C2 latency item (visual-to-logic offset), not a regression. The previous logic frame cannot identify the image the owner saw.
- **F-3 Walkthrough red. Cause unproven; MODEL says environment.** See section 4. Recommended: one isolated rerun of `legacy` only (no builds, no player, nothing else running), as a new labelled run with the original red preserved. A second red in isolation would be a real finding.
- **F-4 Candidate identity caveats.** (a) Source is `168dd22` plus six Unity-rewritten settings files (REPORTED); the G0 record's "Build source SHA" should say so, and Codex should supply the six file names and +/- counts, redacted. (b) The ZIP name uses `S1`; the FINAL order specified `Slice1`. Harmless; identity is the SHA-256. (c) The gameplay DLL embeds a debug-symbol path containing the Windows account folder name (VERIFIED-BY-ME). Acceptable for a private ZIP; do not share the ZIP beyond the owner as is, and a tester build would need that stripped (new hash). (d) The HUD says 0.0.2 and the ZIP says 0.0.25: GD-4 working as designed. (e) Codex says it lacked the FINAL order and the ledger; its packaging check against FINAL is therefore partial. The manifest does list path, size and SHA-256 for every file.
- **F-5 Standalone keyboard: INSUFFICIENT EVIDENCE** in both reports. Editor-injected events scored 55 of 55 in-window; synthetic OS input to the player is unproven. Only the owner's physical A and Escape can settle it, which is why the checklist puts them first.
- **F-6 Performance.** 144 target reached 143.1 FPS (Order 2) and 132.5 (G4); sustained 144 stays unverified. Stalls seen: max frame 254 ms (60 target, Order 2) and 506 ms (G4, 144 target). C2 data.
- **F-7 Test diff `99a1b06`: no objection (SOURCE-READ).** The final-reset check is correct: the reset must be seen no later than one frame after the first sample at or past 88.125 s. Nits, none blocking: the trace wrapper does not flush on failures inside nested yielded steps or a Unity timeout kill; its 60,000-frame budget exceeds what the 125 s timeout allows at 144 FPS; seam traces now log every frame (about 450 KB each).
- **F-8 Process.** T1 frozen before running; T1-R frozen afterwards and labelled diagnostic; originals preserved; scratch tests restored. Good practice. The Order 2 README's header reads "Owner and Admin review"; at writing no review had happened. Do not copy that phrase as a statement that review occurred.

## 7. Claim ledger for GPT's PR
**May state (with label):** the verified rows in section 3; the Order 1 and Order 2 numbers in sections 4 and 5 (REPORTED unless in section 3); PR #59 merged 13:25:04Z by the owner; G0 HELD; official weighted completion 0.40 %; this review's findings with their labels.
**Must not state:** that G4 "passed" (say: deliverables verified; 60 of 61 executions; one red pending an isolated rerun); that the owner's miss was reproduced or explained; that the A+S route is blocked (Codex recommends HOLD; Admin sees no confirmed blocker; owner decides); that standalone input works or fails; that 144 FPS was achieved; that the candidate was built from `168dd22` exactly (say "plus six Unity-rewritten settings files, REPORTED"); that Claude reviewed before the merge of #59; any MDI score change or progress credit from G4 or Order 2; any G0, acceptance or closure.

## 8. Order 3 review
### 8.1 Preconditions (Order 3's own text)
| Precondition | Status |
|---|---|
| Task 2 review | Done: this report |
| No reproducible Slice 1 acceptance blocker | Owner to decide on F-1 (Codex: HOLD; Admin: not a blocker) |
| Owner physical acceptance | NOT RUN |
| Slice 1 G0 recorded against the exact ZIP | HELD |
| Separate owner GO for Order 3 | Not issued |
| `eng-025/slice2` push (asked at G5) | Not authorized |

### 8.2 Faithful to the FINAL order and RO-1 (SOURCE-READ)
G5 = R5-R6 and the push request, G6 = R7, G7 = R8-R9 (RO-1 table). Inert `Update` two-argument contract kept (FINAL §5.1). A-defeat precedence and S menu/result navigation (§5.1-5.2). `PLACEHOLDER-S-00` pattern (GD-3). Existing `Audio.Time` and ±150 ms, labelled PROVISIONAL-C2 (GD-2). Combined flash limit of 3 per rolling second and three aspect ratios (§5.3). Evidence before owner merge (§7). No force-push, no self-merge, no public binary. Rewards, D/F, C2/C3 out of scope. R8 is `s2play` and `s1play` three times each.

### 8.3 Corrections before dispatch (GPT edits; owner approves)
1. **Gate wording vs GD-1.** GD-1 says S-lane engineering may start before Slice 1 G0; Order 3 and the owner checklist ("S1 G0 must precede any S-lane work") say after. Keeping Order 3's stricter gate is sensible: a repair or C2 change to the baseline would force a Slice 2 rebase. Record it explicitly as an owner sequencing decision for this dispatch.
2. **Base and branch.** FINAL §7 ("stack on `eng-025/slice1` HEAD", "PR-2 base = slice1 branch") is out of date because #59 merged. State: create `eng-025/slice2` from the accepted source SHA (`168dd22` unless a repair changes it) and target `main`. Record `git diff --stat <accepted SHA>..<base>` for `Unity` and `Tests` (docs excepted). The slice1 tip `fae3f11` differs from `168dd22` by a docs file only. **Start from the published commits, not Codex's local `cfc1aab`/`fcbf83c`**, whose SHAs differ.
3. **ZIP name and label mapping.** FINAL named `Type001-0.0.25-Slice2-Candidate-Windows-x64.zip`; Slice 1 shipped as `...-0.0.25-S1-...`; Order 3 says 0.0.27. Name the file exactly. Suggest `Type001-0.0.27-S2-Candidate-Windows-x64.zip`, HUD `Development Build 0.0.2  /  SLICE 2 CANDIDATE`, mapping noted in the manifest and report. Owner decides.
4. **Checklist.** Order 3 says "checklist" without naming one. The delivered Owner-Checklist covers Slice 1 only (P01-P13). Prepare an S-lane checklist (S independence, A parity, both-lane aspects, flash, terminal A defeat freezing S, menu/results with S, retry/held-S) for Admin review before dispatch.
5. **Isolation rule.** Add: no Unity builds or standalone players run during Editor regression selections; otherwise mark the run CONTAMINATED (the G4 lesson).
6. **Serialization record.** Add: record `git status --porcelain` before and after each build, list any Unity-rewritten files, and say whether the build ran with them. Carry the result into the G0 record line.
7. **F-1 inheritance.** The S lane copies the A algorithm (FINAL §5.1), so it inherits the exact-edge numerics. S tests must use the same frozen semantics, labelled PROVISIONAL-C2. If the owner chooses a repair first, repair A, re-baseline, then build Slice 2 on it. No S-only fix.
8. **No standalone simulated input claims for S.** Standalone S checks are launch and identity only; S behavior in standalone is the owner's physical test.
9. **Split into three dispatches** at the RO-1 gates: 3A = G5 (scaffold, tests-only reds, push request); 3B = G6 (implementation, R7); 3C = G7 (R8, evidence, ZIP, R9). Each ends with state written and a gate report. MODEL estimate from recorded run times: `s1play` about 10 minutes, `presentation` 7, `legacy` 3, `edit`/`s1edit` seconds; R8 six PlayMode repeats about 60 to 65 minutes alone; R5 to R9 test time about 2.5 hours before implementation and build time. It may not fit one window. Usage is unmeasured.
10. **Optional, owner decides:** run the Order 2 style bin sweep on the S lane (events table, frame times, DSP repeat rate). It adds time; FINAL does not require it.

### 8.4 Decision paths
- **Path A (Admin recommendation):** owner physical test, then record F-1 as known and carried to C2 (or state otherwise), isolated `legacy` rerun if wanted, G0 decision, then Order 3 as corrected.
- **Path B (repair first):** targeted repair order for F-1 only (no epsilon, no tolerance change, no scoring change), new ZIP, new physical test and G0, then re-baseline Order 3.
- **If the owner's physical test shows an inside-box miss:** stop Order 3; investigate with synchronized key and game capture on the hash-matched ZIP; record drop, edge and held-key state.
- **Small order that can go to Codex any time (about 30 minutes wall, no runtime change):** isolated `legacy` rerun, plus the redacted list of the six rewritten settings files.

## 9. GPT PR checklist
- Add this report; add the Order 2 README to `main` (it exists on `eng-025/slice1` at `fae3f11`; the owner opens or merges that route) and index it.
- Progress log and development index: G4 delivered; Order 2 complete with HOLD recommendation; Admin disposition per section 1; PR #59 merged, not G0; ledger movement below.
- MDI: add the G3 evidence link (`https://github.com/Hakler825/Type001/tree/168dd224c7b3e060a2a1b24dafa1d8aff2052473/Tests/Code%20Tests/ENG-025/Slice1/G3`) to the evidence trail only. **No score change.** Official completion stays 0.40 %.
- Record the section 8.3 corrections as a revised Order 3 for the owner's approval. Do not dispatch.
- Public-repo hygiene: no local paths, account names, e-mail or tokens.

**Ledger (my D-order):** done D-01 publish, D-02 Claude review, D-03 canary, D-04 build and manifest, D-05 launch (REPORTED), D-08 third aspect (Editor), D-10 zone coverage at 30 and 144. Open: D-06 standalone keyboard, D-11 sustained 144, D-12 original G2 failure cause (still unconfirmed), D-13 cross-machine (NC-03), D-14 accessibility, owner-only items (physical test, G0, NC-13, NC-21, `slice2` push). Not yet measured from the expanded-testing wish list: second machine, long soak, audio-buffer sensitivity, standalone and Editor parity (blocked by input delivery), owner physical sessions.

## 10. Owner decisions needed
1. Physical test of the 0.0.25 ZIP and result. 2. F-1: known limitation or repair. 3. F-3: isolated `legacy` rerun yes or no. 4. Order 3 gate wording (8.3-1), ZIP name (8.3-3), 3A/3B/3C split (8.3-9). 5. Later: G0, the separate GO and the `slice2` push.

## 11. Non-claims
No Unity run, physical or audio judgement, acceptance, G0, closure or progress credit by Claude. F-2 and F-3 causes and the run-time estimate are MODEL. Usage and window percentages are unknown.
