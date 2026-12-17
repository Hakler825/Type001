# ENG-025 | G3 report for admin and GPT
16 December 2026 • Unity 6000.7.0f1 • VERIFIED-BY-CODEX

**G3 automated checks passed. Stop for review.** Runtime unchanged from 6a5c365. Test-only revision cfc1aab5ca3fd4324dd41da85c1808f9338c0521. No G4 build, physical acceptance, G0, S implementation or progress decision.

| Selection | Result | Classification |
|---|---|---|
| Corrected G2 s1play only | 15/15 | AUTOMATED / SIMULATED-INPUT |
| R3 s1edit | 12/12 | AUTOMATED / MODEL |
| R3 s1play | 15/15 | AUTOMATED / SIMULATED-INPUT |
| R3 edit | 18/18 | AUTOMATED, includes the same 12 model cases |
| R3 presentation | 9/9 | AUTOMATED / SIMULATED-INPUT |
| R3 legacy | 7/7 | AUTOMATED / SIMULATED-INPUT |
| R4 s1play ×3 | 15/15 each | AUTOMATED / SIMULATED-INPUT |

121 executions across nine XML files including the gate-entry rerun. G3 alone accounts for 106 executions and 49 distinct cases (27 new and 22 existing). All tests ran in one Editor session. See runs.csv for UTC timestamps, cases.csv for each ID and metrics.csv for sampled performance.

The second reset must happen by the frame after the first sample at or beyond 88.125 seconds. The 84.375 check and all judgement tolerances remain intact. Traces now write in finally with unscaledDeltaTime. No assertion failed to exercise the exceptional exit this time. Offline verification found x=1140 then x=140 one frame later on all 20 completed seam traces, including P03 and P05 PriorHit. Each recorded 12 pulse starts and a peak of one per rolling second. See edges.csv.

R4 used 1280×720, 1920×1080 and the 16:10 preview (506×316). P07 passed basic geometry. Free Aspect was restored. A 720p preview preset was added in the Editor. No scene or project setting was committed. High-rate samples were 141.83, 140.24 and 142.63 FPS. Sampled pulses ranged from 150.007 to 172.419 ms. Game-only hit/miss captures yielded minimum marker contrast 4.81:1 and feedback text 7.69:1 using bright interior pixels. These are sampled checks, without accessibility certification or an exhaustive visual inspection. Local capture and trace hashes are in local-files.csv.

## Owner direction during testing
The owner accepts the opponent-based 50/50 contest as the battle format. This supersedes the earlier suggestion that the format suited only solo shows. The owner proposes that non-battle solo performances start at zero and award points for hits across A, S and eventually D. Combo and accuracy remain optional Codex suggestions. The owner requests a future moving background test. Consider slow dark cosmic motion while preserving target readability. No such changes were made in G3.

## Decisions
Use a frame deadline instead of a post-edge DSP interval per owner instruction. Reuse the local one-selection helper and archive by run to avoid overwrites. Use Editor previews for layout evidence, with no runtime edits. G3 started at 68% used after the entry rerun (63% initially). Stop at this gate per the usage rule.

Usage at G3 close 93% used, 7% remaining. Publication pending at the window stop.
