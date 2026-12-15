# ENG-021-C1-NEXT — proposed testing phase, not dispatched
Date 2026-12-15. Goal: finish C1 acceptance efficiently and prepare the separately approved presentation artifact, then move toward ENG-003. No owner GO inferred. Existing gates control.

## A. Acceptance evidence follow-up (proposed, separate authorization)
1. Refresh main, identify exact source and local C1 fix-only ZIP, verify SHA256 using PowerShell Get-FileHash; compare expected ef035ccfd13d4b01817db0ae96603b9ad261ee4928d858c1fbf90e6c09cb19da. If different, identify actual artifact; do not claim match. Extract complete player; launch and record build identity, actual launch result and environment without public personal paths.
2. Unity MCP preflight in actual Prototype002 checkout; use licensed Editor UI if unavailable; no upgrades/security changes. Avoid downloading large original LFS archive automatically (GIT_LFS_SKIP_SMUDGE=1); verify needed assets using approved renderer. No changes to original archive.
3. Repeat red suite once on corrected unfixed tree dfc671cbf3d38a22cf44eaaf258fc1907918a765 and green suite once on fix revision 403b5b4fd0d28e780f38d1da6c14bcc0db492d3b in separate local checkouts or isolated revisions. Preserve original evidence, report each run separately, no history rewrite. Optional nonblocking variance follow-up; no runtime changes.
4. Standalone performance comparison if matching original and fix-only distributions available: same machine, resolution, options, target/vsync configuration, scenario and capture conditions; record achieved FPS/frame-time method, 30/60 and 144 if supported. If no comparable baseline or existing measurement facility, report INSUFFICIENT EVIDENCE rather than add runtime telemetry or invent cause. No optimization in this phase.
5. Owner physical checks remaining: exact artifact identity, late/held/repeated A, terminal Escape preference, audible quality/levels/balance if desired. Codex simulated tests cannot substitute for owner physical input. Existing 13 distinct green tests remain baseline. Record pass/fail/blocked/not run separately. Owner decides variance, NC-13 acceptance and G0.

## B. Presentation validation proposal (held)
Requires owner approval T021-14–17 and Claude exact-scope review, plus separate dispatch. Keep fix-only artifact unchanged. Separate identifiable presentation commit; no timing architecture, timer, assets, identity, S/D/F, rewards or telemetry. Default blue-purple meter; valid hit green, miss red, meter-only 150 ms configurable flash separate from scoring ±150 ms; HIT/MISS text; both hit/miss reach existing edge before reset. Existing hit early reset is intentional baseline, correct only here. Terminal logical defeat/input lock unchanged unless owner separately decides Escape behavior.
- T021-14 draft: valid hit +5 exactly once, green once, full hit traversal then reset.
- T021-15 draft: miss −10 exactly once, red once, full miss traversal; expired/repeated input no additional score/flash.
- T021-16 draft: measure configured 150 ms flash with frame quantization noted, independent of scoring/traversal; no full-screen flash.
- T021-17 draft: readable HIT/MISS cue during feedback; no reliance on color alone.
Also preserve all 13 existing tests, add new tests with raw XML; test terminal miss, retry, menu/options/audio and 30/60/144 if supported. Evidence before merge, Codex attribution. Build separate fix-plus-presentation distribution and independently verify hash; retain fix-only artifact. Stop for owner playtest. No self-merge, closure, metric or version claim.

## C. Following stage (planning only)
After applicable owner gates, propose Stage P offline Python tools (arrangement extraction, reward-rate math, independent replay, XML/manifest). C# independent; Python-specific stage blocked if Python unavailable. Stage A C2 timing/latency/telemetry/timer, then Stage B S only, no rewards, then controlled reward experiments. G1 deferral/C3 separation and draft additions still require owner decisions. No ENG-003 work authorized by this plan.

## Reporting
One concise Markdown report, exact SHAs, provenance, commands/results, distinct run counts, source vs automated vs simulated vs physical evidence, raw XML/compact captures and hashes, all limitations. No private recording, secrets, identifying paths or large binaries in public Git. No claim of full clean import or release readiness.

## Binding owner decision — 2026-12-15 (latest)
Owner decisions (2026-12-15): procedural variance ACCEPTED; NC-13 functional correction ACCEPTED; T021-14–17 presentation acceptance tests APPROVED; terminal Escape ENABLED (return to menu during terminal traversal); C3 separation PENDING. These supersede earlier pending decisions, not the historical evidence. G0 and exact tested artifact identity remain unconfirmed; no blanket closure of NC-13/NC-21 or other CAR findings inferred. Presentation scope requires Claude exact-file review and separate owner dispatch. C2/C3/ENG-003 remain held; MDI unchanged.
[Next Codex work order — prepared, not dispatched](../../docs/implementation/ENG-021-C1-PRESENTATION.md).
