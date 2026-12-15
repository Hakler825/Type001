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
C1 remains the only engineering checkpoint in scope. Owner requests default blue/purple, green flash on a valid hit and red flash on a miss. Both hit and miss continue to existing far edge before reset. Expired/repeated input must not trigger duplicate feedback or scoring. Terminal miss retains immediate logical defeat/input lock, completes traversal, then displays defeat. Flash duration not owner-specified; use a documented configurable prototype value (150 ms proposed), independent of scoring window; owner acceptance required. No S/D/F or reward work.
Keep red-green NC-13 test and fix commits separate; add presentation changes in a subsequent identifiable commit with tests for hit/miss colour and full traversal. All nine existing tests must pass for acceptance; report blocked/failing tests explicitly.
Use Python for actual XML summaries, build manifest/checksum verification and evidence analysis, C# for runtime. Follow [language standard](../engineering/PYTHON_CSHARP_STANDARD.md). Verify workspace Python access before implementation. Provide owner-playable C1 executable plus diagnostic testing capability, source, matched captures, raw XML, Python reports, manifest, exact hashes and known limitations; no large archives in ordinary Git. Stop for owner playtest and review; no self-merge. Prior Claude clearance covers Revision 2 only, not these new presentation/tooling additions. Owner physical PY-INT-001 acceptance and review of revised scope pending before dispatch.
