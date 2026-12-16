> **Provenance:** Codex-authored interim engineering report for ENG-025, 2026-12-16, copied verbatim except that one local checkout path is withheld (public-repo hygiene). All results are **REPORTED by Codex**; Claude and GPT have not reproduced them. Raw XML and logs remain private and local. Submitted with ACPR-007.

# ENG-025 | Interim engineering report

16 December 2026 • Type001 • Slice 1 and Slice 2 • Paused during R2

**Decision needed after refresh:** resume at the corrected R2 test-only tree. There is no candidate build to play yet. The owner requested a wrap-up on entering credits and set a 150-credit maximum. The five-hour window reached 100%. The reported reset was 17:38 Toronto time. No automatic restart is scheduled.

## Verified work

- VERIFIED-BY-CODEX • GitHub main and isolated checkout matched de451057978b8d6db1abd77287b6a00d19b73e78. Git 2.56.1.windows.2, Windows, Unity Hub 4.0.3, Unity 6000.7.0f1. Existing WAV inputs matched the historical build manifest. They remain local.
- VERIFIED-BY-CODEX • AUTOMATED and SIMULATED-INPUT. R0 and R1 each passed 6 EditMode, 9 presentation and 7 legacy PlayMode cases in the same Editor session. **22 distinct existing cases, 44 completed executions, zero failures in completed suites.** No new final passes or PHYSICAL results. R0 high-rate sample 143.39 FPS, without a sustained-rate claim.
- SOURCE-READ • TestingBattle serializes the existing rules, including 128 BPM, 90 seconds and a 0.300-second window. No existing assertion conflict was identified. Compiler diagnostics included existing obsolete API warnings. Package Manager reported missing built-in fingerprints. License resolution and baseline execution succeeded. NC-03 remains open.
- No gameplay implementation, new HUD, S lane, candidate ZIP, GitHub push, PR, merge, G0, CAR closure or completion credit. The scaffold exposes constants and existing HUD strings only.

## Local commit chain

Branch eng-025/slice1 in a local isolated checkout (path withheld), project Unity/Prototype002. Original work order ENG-025_CODEX_WORK_ORDER_FINAL_2026-12-16.md.

| Phase | Commit | Result |
|---|---|---|
| R1 | 0dbb2217243287bef8628d6cd78afaf54e5c2a86 | Inert scaffold, all original cases passed |
| R2 | c7b272424785364d2b05a7044d476227a5aca968 | Added 12 model and 15 PlayMode test methods, generated metadata and additive runner selections. Test assemblies compiled. |
| R2 correction | b2f7fc3f297ef014c9a3a0809e562162de4296be | Test-only midpoint fix on disk. NOT RUN in Unity. |

## R2 blocker and recovery

**BLOCKED • AUTOMATED.** Unity consumed s1edit-639330507819450383.request at 20:46:21 UTC. No R2 XML was observed. No individual result is credited. I preserved the request and Editor.log under R2. The Editor may still be busy. I did not force-close it.

**MODEL / SOURCE-READ.** My A03 helper added two positive Int64 double bit patterns before division. A separate signed 64-bit model reproduced a cycle at iteration 64 for 7.5 and 6.5. This is a test defect. The Editor stack was not captured, so the precise stall location is unconfirmed. The correction uses inside + (outside - inside) / 2. No gameplay tolerance changed.

1. Inspect the isolated Editor and any late XML before retrying. If unresponsive, recover only that Editor after checking for unsaved work. Document any session break. Verify the corrected test assembly reloads. Do not rerun the defective commit.
2. Run s1edit on the corrected tree and review A01–A12. Then run s1play for P01–P07. Submit one request at a time through TestResults/C1/request.txt. Preserve all red evidence. An infrastructure hang does not count as a behavioural red. Stop on a second failure of the same step or absent intended reds.
3. Only after the red gate, implement Slice 1 and perform R3 and R4. Outstanding checks include one-attempt scoring, D8 seam, terminal lock and Escape, held input, cue removal, full traversal, timing, three sizes, contrast and flash budget. P07 currently checks the active Game view only. Complete the other capture and offline checks. Preserve the overall match clock.
4. R5–R8 NOT RUN. Stack Slice 2, test independent S tracking and A parity, then repeat and regress. All S timing is PROVISIONAL-C2. R9 NOT RUN. Both Windows builds, manifests, hashes, extractions, launches, owner checklists, reporting and stacked PRs remain outstanding. Locate the matching v2 checklist before delivery. No owner acceptance implied.

## Decisions taken

| # | Question | Options | Choice | Why | Reversible by |
|---|---|---|---|---|---|
| 1 | Checkout | Existing or isolated | Separate short path | Protect prior changes | Archive after delivery |
| 2 | Audio | Regenerate or reuse | Reuse verified local bytes | Preserve audio | Remove local copies after delivery |
| 3 | Settings | Retain or revert | Restored incidental whitespace | Respect allowlist | Separate authorization |
| 4 | R2 stall | Force exit or preserve | Preserve logs and fix test only | Avoid losing Editor work | Controlled recovery |
| 5 | Budget | Continue or pause | Pause before s1play | Owner credit instruction | Resume on request |

## Execution ledger

UTC from Unity XML. EditMode is AUTOMATED. PlayMode uses AUTOMATED and SIMULATED-INPUT. Each row is VERIFIED-BY-CODEX. Raw files are private local evidence and need redaction before public submission.

| Run | XML | Start UTC | End UTC | Passed / total |
|---|---|---|---|---|
| R0 | edit-639330492748404980.xml | 2026-12-16 20:21:17Z | 2026-12-16 20:21:17Z | 6 / 6 |
| R0 | presentation-639330492933569197.xml | 2026-12-16 20:21:35Z | 2026-12-16 20:28:20Z | 9 / 9 |
| R0 | legacy-639330497269797362.xml | 2026-12-16 20:28:47Z | 2026-12-16 20:31:53Z | 7 / 7 |
| R1 | edit-639330499828762645.xml | 2026-12-16 20:33:03Z | 2026-12-16 20:33:04Z | 6 / 6 |
| R1 | presentation-639330499967296173.xml | 2026-12-16 20:33:18Z | 2026-12-16 20:40:03Z | 9 / 9 |
| R1 | legacy-639330504091710144.xml | 2026-12-16 20:40:10Z | 2026-12-16 20:43:16Z | 7 / 7 |

## Completed cases

| Run | Case | Result |
|---|---|---|
| R0 | Type001.Tests.RulesTests.EarlyHoldAndMiss | Passed |
| R0 | Type001.Tests.RulesTests.Edges | Passed |
| R0 | Type001.Tests.RulesTests.Settings | Passed |
| R0 | Type001.Tests.RulesTests.Timeline(30,12,Victory,100) | Passed |
| R0 | Type001.Tests.RulesTests.Timeline(60,8,Draw,50) | Passed |
| R0 | Type001.Tests.RulesTests.Timeline(144,7,Defeat,35) | Passed |
| R0 | Type001.Tests.PresentationTests.DurationOverride | Passed |
| R0 | Type001.Tests.PresentationTests.EscapeEarly | Passed |
| R0 | Type001.Tests.PresentationTests.EscapeEdge | Passed |
| R0 | Type001.Tests.PresentationTests.EscapeNear | Passed |
| R0 | Type001.Tests.PresentationTests.EscapeResult | Passed |
| R0 | Type001.Tests.PresentationTests.FinalHit30 | Passed |
| R0 | Type001.Tests.PresentationTests.FinalMiss60 | Passed |
| R0 | Type001.Tests.PresentationTests.HighRate144 | Passed |
| R0 | Type001.Tests.PresentationTests.NoEscapeRetry | Passed |
| R0 | Type001.Tests.MissTraversalTests.Miss144 | Passed |
| R0 | Type001.Tests.MissTraversalTests.Miss30 | Passed |
| R0 | Type001.Tests.MissTraversalTests.Miss60 | Passed |
| R0 | Type001.Tests.MissTraversalTests.TerminalMiss | Passed |
| R0 | Type001.Tests.PlaybackTests.FullTimeline | Passed |
| R0 | Type001.Tests.PlaybackTests.Walkthrough | Passed |
| R0 | Type001.Tests.SceneTests.ScheduledPairAndReset | Passed |
| R1 | Type001.Tests.RulesTests.EarlyHoldAndMiss | Passed |
| R1 | Type001.Tests.RulesTests.Edges | Passed |
| R1 | Type001.Tests.RulesTests.Settings | Passed |
| R1 | Type001.Tests.RulesTests.Timeline(30,12,Victory,100) | Passed |
| R1 | Type001.Tests.RulesTests.Timeline(60,8,Draw,50) | Passed |
| R1 | Type001.Tests.RulesTests.Timeline(144,7,Defeat,35) | Passed |
| R1 | Type001.Tests.PresentationTests.DurationOverride | Passed |
| R1 | Type001.Tests.PresentationTests.EscapeEarly | Passed |
| R1 | Type001.Tests.PresentationTests.EscapeEdge | Passed |
| R1 | Type001.Tests.PresentationTests.EscapeNear | Passed |
| R1 | Type001.Tests.PresentationTests.EscapeResult | Passed |
| R1 | Type001.Tests.PresentationTests.FinalHit30 | Passed |
| R1 | Type001.Tests.PresentationTests.FinalMiss60 | Passed |
| R1 | Type001.Tests.PresentationTests.HighRate144 | Passed |
| R1 | Type001.Tests.PresentationTests.NoEscapeRetry | Passed |
| R1 | Type001.Tests.MissTraversalTests.Miss144 | Passed |
| R1 | Type001.Tests.MissTraversalTests.Miss30 | Passed |
| R1 | Type001.Tests.MissTraversalTests.Miss60 | Passed |
| R1 | Type001.Tests.MissTraversalTests.TerminalMiss | Passed |
| R1 | Type001.Tests.PlaybackTests.FullTimeline | Passed |
| R1 | Type001.Tests.PlaybackTests.Walkthrough | Passed |
| R1 | Type001.Tests.SceneTests.ScheduledPairAndReset | Passed |

## Changed paths against main

~~~
 .../Prototype002/Assets/Type001/Runtime/Battle.cs  |   4 +
 Unity/Prototype002/Assets/Type001/Runtime/Panel.cs |   7 +-
 Unity/Prototype002/Assets/Type001/Runtime/Stage.cs |   9 +
 .../Type001/Tests/Edit/C1RegressionRunner.cs       |  15 +-
 .../Assets/Type001/Tests/Edit/Slice1BattleTests.cs | 222 +++++++++++
 .../Type001/Tests/Edit/Slice1BattleTests.cs.meta   |   2 +
 .../Type001/Tests/Play/Slice1PresentationTests.cs  | 425 +++++++++++++++++++++
 .../Tests/Play/Slice1PresentationTests.cs.meta     |   2 +
 8 files changed, 680 insertions(+), 6 deletions(-)
~~~
