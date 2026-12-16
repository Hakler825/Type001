# ENG-025 • R2b and G2 gate report

16 December 2026 • Unity 6000.7.0f1 • **G2 HOLD** • No G3 or build

**VERIFIED-BY-CODEX.** Four Unity XML exports, 54 executions of 27 distinct tests. No cases skipped. R2b passed 6/12 EditMode and 3/15 PlayMode. G2 passed 12/12 EditMode and 13/15 PlayMode. The full per-ID tables, UTC times and first assertion diagnostics follow. All PlayMode input was simulated. No physical acceptance, G0, corrective-action closure or progress credit.

## What changed

R2b changed only Slice1PresentationTests.cs. A frame observation uses the stored traversal time or a stable DSP sample. A second read rejects a torn sample. Every sampled frame in the seam scripts compares Open with the unresolved marker centre in the inclusive virtual range 600–680. The tightened test requires drop 11 to resolve on the frame handling the early tap, with one miss, 90 points, a matching timestamp, flash and label. The R2b index stayed at 10, so the required red was observed before G2.

G2 changed only Battle.cs, Stage.cs and Panel.cs. Fresh A presses commit during the four-beat approach. A gap press is ignored, a held key cannot retrigger, and expiry retains strict precedence. The match timer remains visible. NEXT DROP is removed. The existing 0.300 s window and Open expression were preserved. Judge and marker timing were not widened or calibrated.

## Observations and stop decision

- G2 P05_PriorEarly recorded index 11, score 90 and a miss at 80.774 s. G2 P02 recorded a hit at x=632.711, DSP 7.4726667 s, and score 55. The local hit and early-miss images show green HIT +5 and red MISS −10.
- G2 P05_PriorEarly and PriorExpiry completed 5,410 and 5,409 per-frame comparisons respectively. They included 158 left-half and 9 right-half open samples in total. No mismatches appeared in these completed traces. MODEL A03 passed inclusive and adjacent doubles at both edges. Full physical input coverage remains unverified.
- The stale hint and NEXT DROP failures were absent in G2. P03 and P05_PriorHit both failed the last edge bound, not a hit judgement. The previous sample was 88.134 s against a calculated upper bound of 88.130 s. P05_PriorHit reproduced this in R2b and G2. No retry, tolerance change or G3 work followed.
- SOURCE-READ. The upper bound uses the DSP delta from the edge sample to the following reset sample. The 88.130 s limit implies a zero delta plus 5 ms. The sample that first reached x=1140 was 9 ms after 88.125 s. A repeated DSP timestamp can differ from the duration of the actual rendered frame. Failed iterations exit before their end-of-case CSV writes. The precise cause is unconfirmed. The passing expiry trace separately shows x=1136.711 at 88.112667, x=1140 at 88.134 and reset at 88.155333.
- Suggested review before another run: persist the failing trace on assertion failure and measure the frame interval leading into the edge independently of the reset interval. Preserve the ±150 ms judgement and one-frame-plus-5 ms requirement. This proposal is not implemented.

## Decisions taken

| # | Question | Options | Choice | Why | Reversible by |
|---|---|---|---|---|---|
| 11 | Coherent sampling | Live values or validated sample | Reject torn reads, use stored traversal time | No runtime edits in R2b | Test review |
| 12 | Rounded upper double | Immediate penalty or strict expiry | Preserve strict expiry outside Open | Existing A03 contract | Separately reviewed timing decision |
| 13 | Repeated final-edge failure | Change threshold or hold | Hold at G2 | Preserve reproducible evidence | Owner and admin review |
| 14 | Locked desktop | Use stale assembly or wait | Wait for fresh runtime DLL | Verify correct build | No action |

R2b window usage 28% → 34% used. G2 started at 34% used. The state file records end usage. The original XML and game-only captures remain local. Redacted XML and selected CSV traces accompany the evidence. No scene or project setting is part of the commits.
