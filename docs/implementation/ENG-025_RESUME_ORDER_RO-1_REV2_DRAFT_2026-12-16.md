# ENG-025 — Resume order RO-1 rev 2 (replaces RO-1 rev 1)

**Author:** Claude (read-only Project Administrator), 2026-12-16 after 15:59 America/Toronto. **Status: DRAFT, NOT YET DISPATCHED; GPT cross-check pending.** process clarification to `ENG-025_CODEX_WORK_ORDER_FINAL_2026-12-16.md`. It narrows process only. It adds no scope, no authority and no gate change. GPT cross-checks and records it.
**Owner decisions recorded (REPORTED, owner chat 15:59):** (1) pushing branch `eng-025/slice1` **without a PR** is **authorized**; (2) **no run-book cuts**: the FINAL order's run book R0–R9 stays exactly as written, and anything in the FINAL order that differs from Claude's draft was authorized by the owner in GPT's order; (3) Claude oversees what the resume needs and how to focus it, and Codex must watch its usage and get the most output for the least usage.
**Basis (REPORTED, Codex interim report):** branch `eng-025/slice1` at a local isolated checkout (path withheld); R0/R1 passed (22 distinct existing cases, 44 completed executions, 0 failures); R2 commit `c7b272424785364d2b05a7044d476227a5aca968` (12 EditMode + 15 PlayMode test methods) stalled the Editor; test-only fix `b2f7fc3f297ef014c9a3a0809e562162de4296be` is **NOT RUN**. Window reset reported 17:38 Toronto. The owner's earlier 150-credit maximum stays binding unless he changes it.
**Unchanged:** FINAL order §3 allowlists/prohibitions, §4–§5 behavior, §10 STOP list, labels, no self-merge, no squash. G0 held. Progress 0.2 %.

## 1. Push authorization (exact scope)
- Authorized: push **only** `eng-025/slice1`, **no PR**, no force-push, nothing to `main`, at the red gate (G1) and again after later gates if useful for review. Purpose: Claude's read-only review.
- Before every push: privacy scan of the diff (no local paths, usernames, e-mail, tokens; no WAV/audio, no archives, no LFS payloads, no `TestResults`). Attach the scan line to the gate report.
- Pushing `eng-025/slice2` is **not yet authorized**. Ask in the G5 report; the owner decides then.

## 2. Gate plan (every gate is stop-safe: finish the current run, write state, stop)
| Gate | Work (FINAL run book) | Stop-safe output | What Claude checks (focus list; Codex checks only these too) |
|---|---|---|---|
| G1 | Recovery; `s1edit` alone; then `s1play`; **push `eng-025/slice1`** | R2 XML, red/green table vs §4, push done | Reds present in all four groups (immediate early miss, no rescue, terminal early miss, seam early miss); no vacuous green; runner diff keeps every old selection; loops bounded |
| G2 | Implement Slice 1 (three runtime files only); `s1edit`, `s1play` | green XML for new tests | Diff touches only the 3 runtime files + allowlisted tests; A rule matches §4.1; hint gating; no `NEXT DROP`; no reserialization (`git diff --stat`) |
| G3 | R3 (new + existing 22) and R4 (`s1play` ×3) | XML, achieved FPS, flash/contrast numbers | 22 existing still pass; repeats consistent; flash ≤3 per rolling second; contrast thresholds |
| G4 | Slice 1 evidence, **Slice 1 ZIP**, hashes, manifest | ZIP + report; **hand to owner now** | Manifest/hash, extraction, launch, tag text, evidence file list, privacy scan |
| G5 | Slice 2 scaffold (R5) and tests-only (R6); ask re push of `slice2` | red/green table | S reds present; scaffold neutral; S fields non-serialized; `Update(double,bool)` kept |
| G6 | Slice 2 implementation, R7 | green + regression XML | A parity with S on/off; S independence; terminal precedence; S context separation |
| G7 | R8 (`s2play` and `s1play` ×3 each, as ordered), evidence, **Slice 2 ZIP**, R9 | ZIP + final report | Same list as G4 plus both builds extract and launch |
If a window ends mid-gate, the next resume starts at the last written state, not from the beginning.

## 3. Usage rules ("most output for least usage")
1. **State file.** One local uncommitted `ENG025_STATE.md`: gate, commit SHAs, pending request id, expected XML name, next action, open Decisions Taken, and a **usage line** (window % at gate start and end). Read it first on resume; read only the FINAL-order sections the current gate needs. Do not reread the full order, the interim report or earlier history.
2. **One blocking wait per run.** A local uncommitted helper submits each request, then blocks until its XML exists (or a wall-time cap), then prints a **≤10-line** summary: passed/total, failed names, first message line each. No tight polling, no streamed logs. The helper must not modify the runner or run two requests at once; list it in Decisions Taken.
3. **Cheap iteration, expensive proof.** While implementing, iterate with `s1edit` (seconds). Run `s1play` and the regression suites only at gates.
4. **One pass per change batch.** Implement Slice 1 in one editing pass from §6, compile once, fix compile errors at once, no redesign. Keep one Editor open between runs; do not close or reopen it without cause.
5. **Evidence by script, once.** Generate XML summaries, CSV/capture manifests, contrast and flash numbers with one script per gate. Capture only what the order names. No extra GIFs.
6. **Short reports.** One gate report per gate (template §4). Per-case tables go in evidence files, never in chat.
7. **Usage watch.** Record window % at each gate start and end. Do not start a run that cannot finish in the window. Stop at the owner's 150-credit maximum or earlier at a gate. The first gate's cost calibrates the plan; Claude proposes how many windows remain from those numbers.
8. **Deliver early.** Slice 1 ZIP and report go to the owner as soon as G4 passes, before any Slice 2 work.

## 4. Gate report template (≤12 lines)
```
GATE n | usage start->end % | head SHA | runs: id passed/total [label]
reds/greens vs expected: ...
blockers/STOPs: ...
privacy scan: clean/not clean | push: yes/no
decisions taken added: #...
next action: ...
```

## 5. Recovery pitfalls found by reading the runner (SOURCE-READ; NOT RUN)
- The runner silently **returns without consuming** the request if the Editor is compiling/updating/entering Play Mode, if `SessionState "Type001.C1.Run"` is already set, or if the **active scene is dirty**. A request that is never moved to `*.request` points to one of these. A consumed request with no XML points to a hang or crash during the run.
- A stale `Type001.C1.Run` value survives domain reloads. If a run was orphaned and requests stop being consumed, restart that Editor session (after checking for unsaved work).
- Never let a test dirty the active scene. Do not save scenes (prohibited).
- Every bisection/search/wait loop in tests needs a hard cap (64 iterations for double bisection) and a failing message. `[Timeout]` cannot abort a synchronous EditMode loop, so the cap in code is the only guard. Audit all 27 new methods before the next run. An infrastructure hang is never a behavioral red.

## 6. Reference sketch for Slice 1 (Claude; **NOT COMPILED, NOT RUN**; adapt freely, behavior in FINAL §4 governs)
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

## 7. Non-claims
No implementation, test result, acceptance, merge, G0, CAR closure or completion credit is claimed by this order. S-lane timing stays PROVISIONAL-C2. Only the owner's own play is PHYSICAL.
