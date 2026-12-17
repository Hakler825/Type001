# ENG-025 • Order 2 • Slice 1 timing investigation
17 December 2026 · Owner and Admin review · **HOLD for boundary review**

Unity exposed an exact-edge disagreement at two frame rates. On drop 4 the marker center was 680, exactly the right edge, when the double-precision clock had already expired the opportunity. Both frames were expiries with no A down. All **55/55** fresh presses observed within the open interval scored +5. No fresh eligible press was rejected in the sampled interior. The owner's specific physical miss remains unresolved.

## Frozen basis

- Source [168dd22](https://github.com/Hakler825/Type001/commit/168dd224c7b3e060a2a1b24dafa1d8aff2052473), tree 455571a8a947b7d7517df855799c40bdfeb66ede. Windows x64, Unity 6000.7.0f1. Existing G4 scratch Editor with its post-build serialization retained. All 50 tracked Type001 inputs matched the pin after normalizing line endings before the probes.
- Type001-0.0.25-S1-Candidate-Windows-x64.zip, 72,710,668 bytes, SHA-256 1586f975a0bdd37289ca40202c9e6770fce424edf466c50947e7e814a8d99563. Fresh extraction matched all 213 entries. No rebuild.
- T1 SHA-256 788f0b9be38d60ad50ae4a4633dac3bf76f289e9564481a7c67cb33f682c1ee8 frozen before any test. T1-R SHA-256 5cd68f750868e7b5d0b10de1c1c1efff2835a852f976ac1665cad6277a5efadf is a separate diagnostic frozen after the first right-edge observation. Original criteria and results retained.
- Inclusive absolute time difference ≤0.150 s, 128 BPM, four-beat lead 1.875 s. Strict expiry first once time exceeds target + 0.150. An early fresh commitment costs 10 immediately. No rescue or second penalty. No tolerance changes. Marker center in [600,680] virtual px. Bar extends four px each side. Partial overlap, a prior-frame center and a rendered frame are different evidence.

## MODEL

13/13 EditMode tests passed including the 12 existing cases. The added sweep matched the frozen comparison semantics in 198/198 probes. Each of drops 1, 12 and 5 used 51 independently reset grid presses (−250 to +250 ms, step 10), 12 labeled probes at the rounded and representable edges and adjacent doubles, plus three commitment-start probes. Duplicate time values retained. Drop 5 began at 10 points. Pressing at 35.625 s caused defeat. Drop 12 owned the 84.375 s seam.

| Drop | Earliest open double | Latest open double | Nominal −150 / +150 ms |
|---|---:|---:|---|
| 1 | 7.3500000000000005 | 7.6499999999999995 | early miss / pending expiry |
| 12 | 86.100000000000009 | 86.399999999999991 | early miss / pending expiry |
| 5 | 37.35 | 37.65 | hit / hit |

The nominal boundary discrepancy is real even though the existing comparison tests pass. For example, double 7.35 differs from 7.5 by 0.15000000000000036. The marker calculation rounds to 600. At the rounded upper cutoff Open can be false before strict expiry is true. No artificial epsilon was used.

## Instrumented Editor • AUTOMATED / SIMULATED-INPUT

The scratch tests queued Input System state events and observed each frame before Stage.Update and again in LateUpdate. LastChange identifies the resolution time. If expiry preceded A, the first observed down was classified by its own DSP read, with the earlier expiry recorded separately. Raw traces include the frame ID, keyboard state, focus, marker, bounds, Open, planned and current opportunity, DSP, score, index and resolution. Sampled Game view 1024×768, 144.063 Hz reported by Unity. The fixture permits background input. No scanout or physical input timing was inferred.

| FPS target | Early outside | Left inside | Center ±50 ms | Right inside | Late outside | No press | Already expired before A |
|---|---:|---:|---:|---:|---:|---:|---:|
| 30 | 5 | 7 | 6 | 5 | 7 | 6 | 3 |
| 60 | 5 | 7 | 6 | 6 | 6 | 6 | 5 |
| 144 | 6 | 6 | 6 | 6 | 6 | 6 | 6 |

Every press bin reached five or more observed samples and included all five scheduled delay phases. 90 presses across 108 opportunities yielded 55 hits, 16 early misses and 19 late expiries. Of the latter, 14 had expired previously and five expired on the first observed down frame. The 18 skipped opportunities all expired. No double resolution or score deviation. Six cycles per rate including near-edge requests. No makeup needed. For example, a +149 ms request landed at +180.667 ms at 30 FPS and expired. A +151 ms request landed at +147.333 ms at the 144 target and hit.

| Target | Frames | Mean FPS | Frame ms min / median / p95 / max | Repeated DSP | Unpressed right samples | Center vs Open mismatches |
|---|---:|---:|---|---|---:|---:|
| 30 | 8,167 | 29.962 | 3.460 / 33.337 / 33.474 / 87.927 | 199/8161 (2.44%) | 25 | 0/2071 |
| 60 | 16,247 | 59.661 | 3.544 / 16.668 / 16.775 / 254.015 | 3573/16241 (22.00%) | 56 | 1/4089 |
| 144 | 38,923 | 143.129 | 2.954 / 6.945 / 7.053 / 53.595 | 26195/38917 (67.31%) | 123 | 1/9799 |

FPS uses reciprocal mean unscaled interval, excluding each cycle's first delta. Repeats compare successive pre-update DSP values within cycles. Agreement checks use stable unresolved samples during the commitment interval through the resolution frame. Scheduled subframe delays were 0/20/40/60/80 percent of a nominal frame. Median queue-to-observer milliseconds in that order were 33.30/26.79/19.53/13.09/7.36 at 30, 16.70/13.55/10.07/6.82/5.86 at 60 and 6.95/5.54/4.16/2.75/3.19 at 144. Actual delivery varies. Sustained 144 FPS is unverified.

## Reproduction and alternative explanations

1. **Boundary presentation and judgement disagreement.** Reach drop 4, leave it unresolved until DSP 30.150000000000091. In O2F060_1 frame 14083 and O2F144_2 frame 43065, x=680 with stable DSP and Open false. Both lost 10 on expiry. The 60-target A arrived on 14085. The 144-target case had no A. Inspect Battle.Open, Battle.Update and Panel.Position. The float marker cannot distinguish all adjacent double times. This is a reproducible exact-edge inconsistency requiring acceptance review. It does not demonstrate a narrowed middle or authorize a scoring change.
2. **Frame crossing.** At 30 FPS O2F030_5 drop 5, frame 9320 read 37.638 s, x=676.8 and Open true, with A queued after Update. First down on 9321 read 37.680667 s, x=688.178, Open false and expiry 55→45. Also seen at 9546 and at 60 FPS frame 25799. The previous logic frame cannot identify the image the owner saw.
3. **Prior commitment.** O2Extra frame 385 resolved early at 6.000667 s, 50→40. The next down at frame 472 was inside the old marker's passage at x=627.0222. Drop 1 was already resolved. Score stayed 40. Re-pressing a committed opportunity cannot rescue it.
4. **C2 data only.** In O2Stall, A was queued on frame 65196 at 7.451333 s, pre-update x=627.0222. A deliberate 350 ms main-thread stall preceded first observed down at frame 65197, unscaled interval 358.847 ms, time 7.814 s and x=723.733. Expiry cost 10 once. No evidence links a comparable stall to the owner's report. Excluded from normal statistics.

## Stress and independent replay

The T1 PlayMode XML records 35/35 assertions passed. The separate CSV comparison found the two geometry discrepancies above. The 15 original cases retained their assertions including held reload, menu return, retry, terminal lock and Escape, prior hit, prior early and prior expiry at 11→12, cue behavior, seam reset at 84.375 and final reset by the frame after the 88.125 crossing. Additional cases covered repeated, held and gap presses, the 18 timing cycles and one isolated stall. Input held from the gap through drop 2 in O2Extra expired at 15.152667, a new press on drop 3 scored 35, and a repeat left 35 unchanged.

The T1-R EditMode selection passed 13/13, including the same 12 baseline tests. Its diagnostic called the actual private Panel.Position on a transient inactive Stage with a fresh Battle. It reproduced all six expected outcomes three times each. At t=7.35, fresh A gave x=600, Open false and 50→40. At t=7.350001 x=600.000244 and at t=7.5 x=640, both gave 55. For drop 4 after three hits, t=30.150000000000091 gave x=680 and 65→55 with or without fresh A. At t=30.149999 x=679.999756 and A gave 70. These deterministic probes confirm the edge discrepancy. The exact left-edge early miss was reproduced in the model. Neither live right-edge expiry involved a simultaneous fresh press.

## Windows standalone • SIMULATED-INPUT • INSUFFICIENT EVIDENCE

Fresh verified extraction. Fullscreen window configured, borderless 1536×864 capture. Unity reported the display at 144.063 Hz in the Editor. Independent standalone refresh and presented-frame intervals were unavailable. The player displayed SLICE 1 CANDIDATE. The automation reported input activity during initial menu interaction, so the window was reacquired. Simulated Return left the menu visible. Mouse selected Testing Battle. The player pane reported focus at each sampled request. Sky press_key sent single A requests with no intentional hold. Times are wall seconds from the successful mouse request. Capture return times are upper bounds, not display timestamps.

| Drop | Request / capture return | Captured cue and marker | Player |
|---|---|---|---:|
| 1 | 8.014 / 8.416 | PRESS A, right side inside | 50 |
| 2 | 15.510 / 15.959 | PRESS A, right side inside | 40 |
| 3 | 22.881 / 23.162 | Left edge overlap, center just outside | 30 |
| 4 | 30.468 / 30.903 | PRESS A, right half inside | 20 |
| 5 | 37.931 / 38.340 | PRESS A, near center | 10 |

Escape at +25.999 s left battle running. Defeat appeared at +42.737 s, then the player closed with Alt+F4. Four captures show an open cue after the input request with subsequent point loss. The uninstrumented player provides no proof that the keyboard events reached the game, no held-state trace and no precise sample-to-display mapping. Automatic misses remain possible. These observations cannot independently establish a fresh interior miss.

## Owner PHYSICAL • separate evidence and decision

The owner reported a miss with the marker inside the center box. Exact drop, side, held state, recurrence, candidate identity and synchronized hardware capture are unknown for that report. New PHYSICAL test NOT RUN. Preserve the owner's observation independently of the simulated checks.

**Recommendation — HOLD the A+S route.** Route the reproducible numerical boundary discrepancy to a separately scoped repair review. Investigate the physical report with synchronized key and game capture on the hash-matched candidate. Retain the G4 Walkthrough failure independently. No repair, scoring change, acceptance, G0, merge or Task 3 was performed.

## Handoff

T1.md and T1-R.md preserve the frozen criteria. Private evidence includes redacted Unity XML, model.csv, replay.csv, events.csv, rates.csv, groups.csv, per-frame CSVs by case, supplemental test sources and game-only screenshots A1–A5, outcome and menu. The raw originals remain local. Both scratch test sources were restored. All 50 tracked Type001 files matched the pin again. No production settings or assets were edited. Usage meter unavailable at entry and close. Approximately 32 minutes of wall time from 08:18 Toronto, including 24½ minutes for the PlayMode selection. No credit or window percentage inferred.
