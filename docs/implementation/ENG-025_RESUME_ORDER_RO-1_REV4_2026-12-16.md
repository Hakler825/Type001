# ENG-025 — Resume order RO-1 rev 4 (replaces RO-1 rev 3 and rev 2)

**Execution update, 2026-12-16:** Dispatched after the usage refresh. The first completed G1 XML was timestamped 17:47 Toronto. G1 through G3 were executed. G4 awaits owner authorization.

**Author:** Claude (read-only Project Administrator), 2026-12-16 16:45 America/Toronto. **Status: FOR OWNER DISPATCH after the usage refresh (reported about 17:38).** GPT approved the dispatch text and the G1 rule (REPORTED, 16:27–16:29). GPT has **not** reviewed this file's text: the hang rule, §7 coverage checklist, MISSING-ID rule and the budget correction are process-only and unreviewed by GPT. The owner dispatches. **Type:** process clarification to `ENG-025_CODEX_WORK_ORDER_FINAL_2026-12-16.md`. It narrows process only. It adds no scope, no authority and no gate change. On any conflict the FINAL order's behavioral requirements win.
**Changes from rev 3:** the **150-credit ceiling is removed** (§0, §3.7, Appendix A) per the owner's correction at 16:39 (REPORTED): 150 was only what remained at the end of the last test, not a set limit, and Codex resumes with a full five-hour window at 100 %. Usage discipline is kept, now tied to the window. Nothing else changed.
**Changes from rev 2 (carried in rev 3):** (a) G1 is complete only when **both** `s1edit` and `s1play` have valid XML (GPT correction, accepted); (b) infrastructure hang rule made explicit with a cheap diagnostic; (c) §0 approval and status record; (d) §7 testing-coverage checklist so nothing in the FINAL test plan is dropped while saving usage; (e) header text repaired; (f) dispatch text recorded in Appendix A. Rev 2 (committed as the DRAFT file) is superseded; GPT marks it so in the index.
**Owner decisions recorded (REPORTED, owner chat 15:59):** (1) pushing branch `eng-025/slice1` **without a PR** is **authorized**; (2) **no run-book cuts**: the FINAL order's run book R0–R9 stays exactly as written, and anything in the FINAL order that differs from Claude's draft was authorized by the owner in GPT's order; (3) Claude oversees what the resume needs and how to focus it, and Codex must watch its usage and get the most output for the least usage.
**Basis (REPORTED, Codex interim report):** branch `eng-025/slice1` in a local isolated checkout (path withheld); R0/R1 passed (22 distinct existing cases, 44 completed executions, 0 failures); R2 commit `c7b272424785364d2b05a7044d476227a5aca968` (12 EditMode + 15 PlayMode test methods) stalled the Editor; test-only fix `b2f7fc3f297ef014c9a3a0809e562162de4296be` is **NOT RUN**. **Budget:** the earlier 150-credit figure was only what remained at the end of the last window (owner, 16:39, REPORTED); it is **not** a limit. Codex resumes with a full five-hour window at 100 %. The owner may set a cap later.
**Unchanged:** FINAL order §3 allowlists/prohibitions, §4–§5 behavior, §10 STOP list, labels, no self-merge, no squash. G0 held. Progress 0.2 %.

## 0. Approval and status record
| Item | Status |
|---|---|
| RO-1 rev 4 | Dispatch text and G1 rule GPT-approved (REPORTED, owner relay). Rest of this file not yet reviewed by GPT (process-only). |
| Codex | Authorized to resume at **G1** upon owner dispatch. Not before. |
| Claude | Read-only gate reviewer. Gives a short go/no-go per pushed gate. |
| G2 | **Held** until Claude's G1 review and the owner's go. |
| Slice 2 push (`eng-025/slice2`) | **Not authorized.** Asked for at G5. |
| Budget | No fixed credit cap. Full five-hour window at 100 % (owner, 16:39, REPORTED). Usage discipline stays (§3). |
| G0 / progress | Held / 0.2 %. |
| Housekeeping (not blocking) | Repo header, documentation index, admin ledger: GPT, later. |

## 1. Push authorization (exact scope)
- Authorized: push **only** `eng-025/slice1`, **no PR**, no force-push, nothing to `main`. **First push happens at the end of G1, after both R2 selections have valid XML** (§2). Later pushes after later gates are allowed for review.
- Before every push: privacy scan of the diff (no local paths, usernames, e-mail, tokens; no WAV/audio, no archives, no LFS payloads, no `TestResults`). Attach the scan line to the gate report.
- If G1 cannot complete because of an infrastructure block, **do not push**. Report the block (§5, hang rule). The owner decides whether a diagnostic push is wanted.

## 2. Gate plan (every gate is stop-safe: finish the current run, write state, stop)
| Gate | Work (FINAL run book) | Stop-safe output | What Claude checks (focus list; Codex checks only these too) |
|---|---|---|---|
| **G1** | Recovery; run **`s1edit` alone**; confirm the expected behavioral reds; **then run `s1play`** and preserve its XML; **push `eng-025/slice1`** | **Both** R2 XMLs valid; red/green table vs FINAL §4 per test ID; push done | Both XMLs present and valid; reds present in all four groups (immediate early miss, no rescue, terminal early miss, seam early miss); presentation reds reported per P-test; no vacuous green; runner diff keeps every old selection; all loops bounded |
| G2 | Implement Slice 1 (three runtime files only); `s1edit`, `s1play` | green XML for new tests | Diff touches only the 3 runtime files + allowlisted tests; A rule matches §4.1; hint gating; no `NEXT DROP`; no reserialization (`git diff --stat`) |
| G3 | R3 (new + existing 22) and R4 (`s1play` ×3) | XML, achieved FPS, flash/contrast numbers | 22 existing still pass; repeats consistent; flash ≤3 per rolling second; contrast thresholds |
| G4 | Slice 1 evidence, **Slice 1 ZIP**, hashes, manifest | ZIP + report; **hand to owner now** | Manifest/hash, extraction, launch, tag text, evidence file list, privacy scan |
| G5 | Slice 2 scaffold (R5) and tests-only (R6); ask re push of `slice2` | red/green table | S reds present; scaffold neutral; S fields non-serialized; `Update(double,bool)` kept |
| G6 | Slice 2 implementation, R7 | green + regression XML | A parity with S on/off; S independence; terminal precedence; S context separation |
| G7 | R8 (`s2play` and `s1play` ×3 each, as ordered), evidence, **Slice 2 ZIP**, R9 | ZIP + final report | Same list as G4 plus both builds extract and launch |

**G1 completion rule (binding):** G1 is **not complete** until `s1edit` and `s1play` have each produced valid XML. `s1edit` runs first and alone. Only after it shows the required behavioral reds is `s1play` run. A run with no XML is a block, not a result.
**Red/green reporting at G1:** list every new test ID as RED or GREEN with its first message line, in the evidence file. The chat report carries counts and the four-group check only. A test expected to be red that is green must be explained in one line (possible vacuous assertion). If any of the four reds has no behavioral red, **stop and report**.
If a window ends mid-gate, the next resume starts at the last written state, not from the beginning.

## 3. Usage rules ("most output for least usage")
1. **State file.** One local uncommitted `ENG025_STATE.md`: gate, commit SHAs, pending request id, expected XML name, next action, open Decisions Taken, and a **usage line** (window % at gate start and end). Read it first on resume; read only the FINAL-order sections the current gate needs. Do not reread the full order, the interim report or earlier history.
2. **One blocking wait per run.** A local uncommitted helper submits each request, then blocks until its XML exists (or a wall-time cap), then prints a **≤10-line** summary: passed/total, failed names, first message line each. No tight polling, no streamed logs. The helper must not modify the runner or run two requests at once; list it in Decisions Taken.
3. **Cheap iteration, expensive proof.** While implementing, iterate with `s1edit` (seconds). Run `s1play` and the regression suites **only at gates** (G1 is a gate: `s1play` runs once, after `s1edit`).
4. **One pass per change batch.** Implement Slice 1 in one editing pass from §6, compile once, fix compile errors at once, no redesign. Keep one Editor open between runs; do not close or reopen it without cause.
5. **Evidence by script, once.** Generate XML summaries, CSV/capture manifests, contrast and flash numbers with one script per gate. Capture only what the order names. No extra GIFs.
6. **Short reports.** One gate report per gate (template §4). Per-case tables go in evidence files, never in chat.
7. **Usage watch.** Record window % at each gate start and end. Do not start a run that cannot finish in the window. There is no fixed credit cap, but the window is finite: when less than about 10 % of it remains (Claude's default, adjustable by the owner), do not start a new run; finish the current run only if it can complete, write state and stop at the next stop-safe point. Stop earlier at any gate the order calls for. The first gate's cost calibrates the plan; Claude proposes how many windows remain from those numbers.
8. **Deliver early.** Slice 1 ZIP and report go to the owner as soon as G4 passes, before any Slice 2 work.
9. **Savings never cut tests.** These rules change how runs are scheduled and reported, never which tests exist or which must run at a gate (§7).

## 4. Gate report template (≤12 lines)
```
GATE n | usage start->end % | head SHA | runs: id passed/total [label]
reds/greens vs expected: ...
blockers/STOPs: ...
privacy scan: clean/not clean | push: yes/no
decisions taken added: #...
next action: ...
```

## 5. Recovery pitfalls and hang rule (SOURCE-READ; NOT RUN)
- The runner silently **returns without consuming** the request if the Editor is compiling/updating/entering Play Mode, if `SessionState "Type001.C1.Run"` is already set, or if the **active scene is dirty**. A request that is never moved to `*.request` points to one of these. A consumed request with no XML points to a hang or crash during the run.
- A stale `Type001.C1.Run` value survives domain reloads. If a run was orphaned and requests stop being consumed, restart that Editor session (after checking for unsaved work).
- Never let a test dirty the active scene. Do not save scenes (prohibited).
- Every bisection/search/wait loop in tests needs a hard cap (64 iterations for double bisection) and a failing message. `[Timeout]` cannot abort a synchronous EditMode loop, so the cap in code is the only guard. Audit all 27 new methods before the next run. **Midpoints use overflow-safe arithmetic** (the interim report's suspected cause was adding two positive 64-bit bit patterns before halving).
- **Hang rule:** a run that is consumed but produces no XML within the wall-time cap is an **infrastructure block**, never a behavioral red and never a pass. Before restarting the Editor, save the last 20 lines of the Editor log to the evidence folder (path-scrubbed) so the stall location stops being unconfirmed. Then restart, fix the cause, and rerun. Two blocks in a row on the same run: stop and report.

## 6. Reference sketch for Slice 1 (Claude; **NOT COMPILED, NOT RUN**; illustrative only; behavior in FINAL §4 governs)
```csharp
// Rules (const members are not serialized)
public const double TravelBeats = 4.0, CommitmentLeadBeats = 4.0;
public double Travel => TravelBeats * 60 / bpm;     // 1.875 s at 128 BPM
public double Lead   => CommitmentLeadBeats * 60 / bpm;

// Battle
public void Update(double time, bool down)
{
    if (Outcome != Result.Playing) return;
    while (time > Next + rules.window / 2 && Outcome == Result.Playing) Resolve(false, time);
    if (Outcome == Result.Playing && time >= 0 && down && !held && time >= Next - rules.Lead)
        Resolve(Open(time), time);          // in window = hit, earlier in the zone = immediate miss
    held = down;                            // every call
    if (time >= rules.duration && Outcome == Result.Playing)
        Outcome = Player == Rival ? Result.Draw : Player > Rival ? Result.Victory : Result.Defeat;
}
```
Stage/Panel to-do list (Slice 1): `travel = rules.Travel` in `AdvanceMarker`; replace the 500 px clamp meaning with `TravelBeats*125`; add read-only `CueText`, `HintText`, `LabelText` on `Stage` and make `Panel` draw those same strings; cue = `PRESS  A` when `Open`, `FINAL BARS` when `Next==∞`, else empty (no NEXT DROP); hint only when Playing, not Traversing, no label active; header tag text; code-drawn HUD polish and flash/contrast checks per FINAL §4.3.
For Slice 2 use the same algorithm on a separate lane (`sHeld`, `SIndex`, `sBeats`, `sWindow`) with no score effect, per FINAL §5.

## 7. Testing coverage checklist (nothing dropped; FINAL order governs details)
| Coverage | Where it runs | Gate |
|---|---|---|
| Existing 22 distinct cases (6 EditMode, 9 presentation, 7 legacy PlayMode) | regression selections `edit`, `presentation`, `legacy`/`miss`/`full` as in the runner | G3 full pass (R3); already passed at R0/R1 |
| Slice 1 EditMode tests (A01–A12 as built) | `s1edit` | G1 red, G2 green, G3 with regression |
| Slice 1 PlayMode and presentation tests (P01–P07 as built) | `s1play` | G1 red/green table, G2 green, G3/R4 ×3 |
| Boundary exactness, terminal and seam early-miss, no-rescue | `s1edit` | G1–G3 |
| FPS, three-aspect capture, offline contrast and flash checks | script at gate | G3–G4 |
| Slice 1 ZIP hash, extraction, launch, candidate tag text | R-run packaging | G4 |
| Slice 2 model tests (S01–S09) and lane play tests (L01–L07) | `s2*` selections | G5 red, G6 green, G7 |
| A parity with S on/off; S independence; terminal precedence | EditMode and PlayMode | G6–G7 |
| R8 repeats (`s2play` and `s1play` ×3 each), Slice 2 ZIP, R9 final | as FINAL run book | G7 |
At G1 the report maps each of the 27 R2 methods to its FINAL test ID in the evidence file. A FINAL test ID with no corresponding method is listed as MISSING for Claude's review, not silently added or skipped.

## 8. Non-claims
No implementation, test result, acceptance, merge, G0, CAR closure or completion credit is claimed by this order. S-lane timing stays PROVISIONAL-C2. Only the owner's own play is PHYSICAL.

## Appendix A — Dispatch text (owner pastes after the refresh)
> Resume ENG-025 at gate G1. Authority: the FINAL work order (ENG-025_CODEX_WORK_ORDER_FINAL_2026-12-16) plus RO-1 rev 4 (`docs/implementation/ENG-025_RESUME_ORDER_RO-1_REV4_2026-12-16.md`, or the copy the owner attaches). The owner dispatches RO-1 rev 4; GPT agreed the dispatch text and the G1 rule. If documents differ, the FINAL order's behavioral requirements win. The C# sketch is illustrative and was never compiled.
> 1. Recover the Editor. Keep the local R2 correction commit `b2f7fc3`. It has never been run.
> 2. Run `s1edit` alone first. Report which behavioral reds appear. If any of the four expected groups has no behavioral red, stop and report. Once `s1edit` produces the required behavioral reds, run `s1play` and preserve its XML evidence. Complete both R2 selections before declaring G1 complete.
> 3. Run a privacy scan on the diff, then push `eng-025/slice1` only. No PR, no force-push, nothing to `main`.
> 4. Stop after G1. Send a gate report of 12 lines or fewer with a usage line.
> Usage: there is no fixed credit cap; you have a full five-hour window. Still use the least usage for the most output: log window % at each gate start and end, never start a run that cannot finish in the window, and stop at a gate with state written when about 10 % remains. Keep a local state file, run one blocking wait per run, and keep summaries to 10 lines or fewer.
