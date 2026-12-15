# 0.0.2.1 — approved stability framework
Owner approval 2026-12-15 following Claude rulings R1–R13. Baseline 9db6171ab9bdeb42c6fb7168b9802909f6ce88ec. C1 ONLY authorized. Each checkpoint separate commit and test record; stop for owner physical C1 playtest before C2, then obtain authorization. C3 separately authorized; 0.0.3 only after owner accepts full patch and authorizes implementation. No S/reward code in patch.

## C1 — NC-13 only
Reproduce defect before changing code; verify or reject hypothesis Battle.Resolve advances Index and Panel uses Next. Separate logical and visual lifecycles. Hit/miss resolves once; expired inputs cannot score; playhead passes target and reaches end before reset. At terminal expiry register defeat and disable input immediately, finish existing traversal, then display defeat feedback. Preserve 50/50, +5/-10, ±150ms, 12 drops, 90s, audio and outcomes. No timing architecture, timer, asset or identity changes. Tests T021-01 once-only, 02 full traversal, 03 expired input, 04 terminal miss, 09 regression, 13 readable continuous capture. Include hit, ordinary miss, terminal miss, repeated input, expired attempt. 30/60 FPS required, 144 if supported. Stop and deliver owner-playable local build and evidence; no merge.

## C2 — pending authorization
T021-05 measure event-clock to DSP relationship, judge event timestamps, explicit logged frame fallback; 06 integer latency offset ±200ms default 0 persisted, every telemetry row; 07 terminal timer freeze; 10 local telemetry. Session type physical/simulated/automated; per-event timing, input, opportunity, judgement, dominance, reward state, config, run/build IDs; summary inputs, hit rate, mean/spread offsets, later taps offered/hit. No personal data/network; commit evidence samples only. Keep 300ms window.

## C3 — pending authorization
T021-08 missing audio controlled handling; 11 identity and final Console evidence. T021-09 regression across all checkpoints; T021-12 clean import, automated tests and Windows execution. Retry clean import once during patch with fresh Hub sign-in or authorized separate OS profile; exact error if blocked, no security weakening. Blocked does not prevent internal prototype progression but prohibits external distribution and reproducibility claims. C1 evidence is not full patch acceptance.

## Governance
T021-01–13 and T003-01–09 owner-approved framework. No self-certified closure. Four future reward configurations approved for experimentation, not production. MDI unchanged. Claude read-only per latest owner direction; owner merges.

## C1 independent review addition
Mandatory automated PlayMode miss test: assert expiry, one penalty, visual playhead passes target and reaches far edge before reset, and expired input cannot score. Continuous readable capture T021-13 remains separately required. No C2 work.

## Revision 2 — mandatory administrative acceptance amendments (2026-12-15)
1. Red-green proof: run the new automated PlayMode miss regression against the unfixed baseline first; record failure attributable to NC-13, not infrastructure. Then run against the fix and record pass. If baseline passes, correct the test before proceeding.
2. Before/after: capture identical miss scenario, input and configuration before and after; retain readable continuous evidence of traversal and reset. Small PNG frame strip or short GIF; a strip must preserve sequential coverage. No large clips or archives in ordinary Git history (NC-05).
3. Terminal miss: at expiry register defeat and disable battle input immediately; finish the existing meter traversal, then display defeat feedback. Report exact implemented sequence for owner playtest. No late scoring or change to traversal speed/duration.
4. Far edge means the existing end of the meter. A read-only panel accessor for playhead position/reset observation is permitted solely for testing, without behavior change; disclose in PR.
5. If reproduction implicates a cause outside the Battle/Panel scoring-versus-visual lifecycle split (including audio clock), STOP and report; do not broaden scope.
6. Run all nine existing tests and report actual results and totals separately (EditMode 6 plus new, PlayMode 3 plus new). Failures or blocked tests remain explicit; no acceptance claim without evidence.
7. Record target frame rate and vsync configuration for 30/60 FPS and 144 if supported, plus achieved rate where measurable. Record SHA-256 of owner-playable build artifact and identify exact hashed file. Keep NC-13 fix in an identifiable commit separate from test-only commits; preserve red-green evidence.

The [Revision 2 work order](ENG-021-C1.md) governs dispatch. No C2 authorization.

## Dispatch clarification
Claude reported exact-file comparison of merged PR #21 work order blob 4b42d34 and cleared Revision 2 for dispatch (document review only; no runtime validation). Owner directs two non-blocking corrections without further administrative review. Read-only accessor and regression test must be committed before the fix, on otherwise unfixed code; record the red run before implementing the correction. Codex availability pending.

## Owner presentation direction and Python-assisted validation — 2026-12-15
C1 remains the only engineering checkpoint in scope. Owner requests default blue/purple, green flash on a valid hit and red flash on a miss. Both hit and miss continue to existing far edge before reset. Expired/repeated input must not trigger duplicate feedback or scoring. Terminal miss retains immediate logical defeat/input lock, completes traversal, then displays defeat. Owner selects configurable 150 ms flash duration, independent of scoring window. No S/D/F or reward work.
Keep red-green NC-13 test and fix commits separate; add presentation changes in a subsequent identifiable commit with tests for hit/miss colour and full traversal. All nine existing tests must pass for acceptance; report blocked/failing tests explicitly.
Use Python for actual XML summaries, build manifest/checksum verification and evidence analysis, C# for runtime. Follow [language standard](../engineering/PYTHON_CSHARP_STANDARD.md). Check workspace Python access; if blocked continue C# and mark Python steps BLOCKED. Provide two separately hashed owner-playable C1 distributions and restricted diagnostic testing capability, source, matched captures, raw XML, Python reports, manifest, exact hashes and known limitations; no large archives in ordinary Git. Stop for owner playtest and review; no self-merge. Prior Claude clearance covers Revision 2 only, not these new presentation/tooling additions. PY-INT-001 owner launch accepted; presentation commit acceptance criteria and exact-file administrative review pending before commit 3 dispatch.

## Administrative conditions and owner decisions — 2026-12-15
P-1: Commit order: test-only accessor and red regression; NC-13 fix; separate presentation commit. Owner selects two separate hashed Windows executables/distributions: fix-only and fix-plus-presentation. NC-13 evidence comes from commit 2, not presentation.
P-2: T021-14–17 below are DRAFT, explicitly pending owner approval. Only commit 3 is held until approved and exact revised presentation scope reviewed by Claude.
P-3: Owner selects HIT/MISS text labels accompanying green/red meter-only flashes; default blue-purple. No full-screen flash. Report accessibility cue and actual flash frequency in PR.
P-4: Record baseline hit traversal as well as miss traversal before changes. Owner previously explicitly requested both hits and misses reach existing far edge; if baseline hits reset early, implement that additional hit behavior in presentation commit, not NC-13 fix.
Y-1: Verify Python access, but if blocked mark Python steps BLOCKED and continue C# correction, Unity test runner XML and evidence. C1 acceptance must be reproducible with Unity/C# alone. Python is optional offline analysis, not a dispatch or acceptance dependency.
Y-2: Record exact hashed artifact and independently verify SHA-256 using non-Python tooling (e.g. PowerShell Get-FileHash), for both distributions.
Y-3: Record interpreter origin, exact path, version, executable SHA-256 and which interpreter ran each step; obtain actual local CPython provenance from test report, do not guess.
S-1: Diagnostics limited to read-only accessor and existing test hooks; any optional owner-facing diagnostic toggle off by default and documented. No telemetry, latency offsets, timer changes, time-scale manipulation or audio-clock manipulation.
### Draft acceptance tests — NOT APPROVED
- T021-14: Valid hit flashes green exactly once, dominance gain unchanged.
- T021-15: Miss flashes red exactly once; expired/repeated input produces no additional flash or scoring.
- T021-16: Owner-selected 150 ms configurable flash duration, separately named from ±150 ms scoring window, no change to scoring or traversal timing.
- T021-17: HIT/MISS text accompanies each meter flash.
Owner approved two executables, labels and 150 ms, but expressly withheld acceptance-test approval. Original NC-13 clearance unchanged; commit 3 held; commits 1–2 authorized. C2/C3/0.0.3 locked.

## Binding owner dispatch clarification — 2026-12-15
Owner explicitly agrees with Claude: Codex may begin commits 1 (test-only accessor and red regression) and 2 (NC-13 correction and green validation) immediately, independently of T021-14–17. Preserve all original C1 acceptance requirements, deliver fix-only hashed distribution and evidence, then stop for owner playtest/review. Commit 3 presentation remains prohibited until owner approves T021-14–17 and Claude verifies revised presentation scope. Any earlier expanded-dispatch hold applies only to commit 3, not commits 1–2. C2, C3 and 0.0.3 remain locked. No self-merge, closure or MDI credit. This clarification supersedes conflicting dispatch wording.

## C1 implementation checkpoint — 2026-12-15
PRs 28–30 merged at 8dcf6332c425b0aa049cab2353e3a575a474aa8a; fix-only engineering artifact derived from 0.0.2, not 0.0.3. Public XML confirms 3 intended red failures on repaired unfixed baseline and 13 distinct green passes (6 EditMode, 7 PlayMode; 9 existing + 4 new). First test commit failed compilation; extra test-only repair violated exact commit requirement; disposition pending. GPT source/evidence review, not runtime validation: [GPT evidence review](../../docs/reviews/ENG-021-C1_GPT_REVIEW_2026-12-15.md). [C1 evidence](../../Tests/Code%20Tests/ENG-021-C1/README.md). Owner physical playtest evidence received; formal acceptance and G0 pending, standalone launch not verified. Presentation, C2/C3 and ENG-003 remain held. MDI 0.2% unchanged.

## ACPR-003 administrative reconciliation — 2026-12-15
[ACPR-003 Claude review and GPT response](../../CLAUDE_ADMIN_REVIEW_ACPR-003_C1_EVIDENCE_2026-12-15.md). Claude recommends accepting the test-only repair variance; GPT agrees, owner decision pending. No history rewrite. Physical acceptance and G0 pending. Three red cases are not three independent runs; optional repeat and standalone frame-rate remeasurement require separate authorization and do not block physical testing. No closure or MDI change; no new engineering GO.
C2 investigation context: long-stall multi-miss and same-update miss/hit visual behavior; source hypotheses only. Escape lock owner preference pending. C3 separation and G1 presentation deferral proposed for ENG-003; existing prerequisites unchanged pending explicit owner decision. Presentation and C2/C3 remain held.

## Owner playtest update — 2026-12-15
Owner physical gameplay completed; sampled recording supports ordinary miss full traversal, terminal edge before defeat feedback, observed scoring, draw, retry and options. Owner confirms in-game audio worked; the shared recording did not capture sound for listening assessment. Do not infer an audio defect or subjective audio/channel quality from it. Normal Escape reported working; terminal Escape, late/held/repeated physical input, isolated hit traversal, actual game FPS and exact executable/Editor identity remain unconfirmed. GPT and Claude recommend functional NC-13 and variance acceptance; owner formal decisions/G0 pending. Video remains private. [Owner record](../../Tests/Dev%20Tests/BUILD_C1_OWNER.md). [Next test plan — proposed](../../docs/implementation/ENG-021-C1_NEXT_TEST_PLAN.md). No presentation/C2/C3/ENG-003 GO or MDI change.

## Binding owner decision — 2026-12-15 (latest)
Owner decisions (2026-12-15): procedural variance ACCEPTED; NC-13 functional correction ACCEPTED; T021-14–17 presentation acceptance tests APPROVED; terminal Escape ENABLED (return to menu during terminal traversal); C3 separation PENDING. These supersede earlier pending decisions, not the historical evidence. G0 and exact tested artifact identity remain unconfirmed; no blanket closure of NC-13/NC-21 or other CAR findings inferred. Presentation scope requires Claude exact-file review and separate owner dispatch. C2/C3/ENG-003 remain held; MDI unchanged.
[Next Codex work order — prepared, not dispatched](../../docs/implementation/ENG-021-C1-PRESENTATION.md).

## Revision 2 adoption — 2026-12-15 (latest binding owner direction)
Owner approves T021-18, T021-19 and T021-20, revised G0 requirement, and adoption of Claude Revision 2 with GPT's six amendments (2026-12-15). T021-14–17, NC-13 functional acceptance, procedural variance and terminal Escape direction remain approved. G0 is not a presentation dispatch prerequisite; owner must record G0 against the new verified hashed artifact before any ENG-003 stage. G0 is not granted now. C3 separation remains pending; existing ENG-003 prerequisites otherwise unchanged. Separate explicit owner dispatch is still required; no runtime work authorized by adoption.
[Canonical presentation work order, Revision 2](../../docs/implementation/ENG-021-C1-PRESENTATION.md). Six GPT refinements included: recognizable green/red, zero-slack edge precedence, logical scoring parity with documented frame quantization, baseline retry semantics, targeted source/dependency reading, recoverable prompts distinguished from blockers. Earlier conflicting presentation gate/approval statements are historical and superseded; no blanket CAR closure, test result, runtime modification or MDI credit.
