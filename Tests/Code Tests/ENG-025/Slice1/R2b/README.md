# ENG-025 • R2b | Slice 1

16 December 2026 • Unity 6000.7.0f1 • VERIFIED-BY-CODEX

Test-only source commit 43c6fe6484e772dbfb3a1fabdaaf8ef41b40a983 on the G1 scaffold. No runtime edits in this pass. Five-hour usage moved from 28% to 34% used.

## Decision to enter G2

P05_PriorEarly is RED for the required reason. A fresh A press was queued in the approach at 80.7526667 s. On the next frame the opportunity index was still 10 instead of 11. This rules out the former false green from waiting for expiry. The expected A01, A04, A09 and A10 failures remain.

P02 progressed past the position comparison and failed because the old hint returned during traversal. P03 still found NEXT DROP. P05_PriorHit unexpectedly failed the final edge time assertion at 88.134 s against a bound of 88.130 s. That assertion uses the next DSP sample interval, which can be zero. The cause is unconfirmed. No judgement or assertion tolerance changed.

## How to read these results

RED and GREEN are Unity assertion outcomes. EditMode uses synthetic time. PlayMode uses the Unity Input System. Neither establishes PHYSICAL keyboard behaviour. During the seam scripts the test compares the centre of each unresolved marker against the inclusive virtual x range 600–680 and checks agreement with Open at the same sampled time. Committed traversals stay ineligible. A second read detects an unstable DSP sample, never supplies the comparison value. Position and label timing during traversal use the stored visual timestamp. This checks sampled logical geometry, not rendered pixels or hardware latency.

## s1edit • AUTOMATED / MODEL

[s1edit-639330593145562593](s1edit-639330593145562593.xml) • 2026-12-16 23:08:35Z to 2026-12-16 23:08:35Z • 6/12 passed

| ID | Method | Result | Observation |
|---|---|---|---|
| A01 | A01_LeadInclusive | RED | Expected: 1 But was: 0 |
| A02 | A02_BeforeLeadHeld | GREEN | Passed |
| A03 | A03_DoubleEdges | RED | Expected: 1 But was: 0 |
| A04 | A04_NoRescue | RED | Expected: 40 But was: 55 |
| A05 | A05_NoRepeat | RED | Expected: 1 But was: 0 |
| A06 | A06_HeldAcrossApproachAndSeam | GREEN | Passed |
| A07 | A07_Gaps | GREEN | Passed |
| A08 | A08_StrictExpiry | GREEN | Passed |
| A09 | A09_TerminalEarly | RED | Expected: Defeat But was: Playing |
| A10 | A10_SeamOwnership | RED | Expected: 12 But was: 11 |
| A11 | A11_FrameGrids | GREEN | Passed |
| A12 | A12_Contract | GREEN | Passed |

- MODEL target=7.5 inclusive=7.3500000000000005 outside=7.35

## s1play • AUTOMATED / SIMULATED-INPUT

[s1play-639330593210855499](s1play-639330593210855499.xml) • 2026-12-16 23:08:42Z to 2026-12-16 23:16:46Z • 3/15 passed

| ID | Method | Result | Observation |
|---|---|---|---|
| P01 | P01_Early144 | RED | First approach press did not commit Expected: 1 But was: 0 |
| P01 | P01_Early30 | RED | First approach press did not commit Expected: 1 But was: 0 |
| P01 | P01_Early60 | RED | First approach press did not commit Expected: 1 But was: 0 |
| P02 | P02_Hit | RED | Expected: <empty> But was: "Press A as the white line enters the blue zone" |
| P03 | P03_Cues | RED | Expected: not String containing "NEXT DROP" But was: "NEXT DROP / 7.7 s" |
| P04 | P04_EscapeEarly | RED | Early A must commit now Expected: 5 But was: 4 |
| P04 | P04_EscapeEdge | RED | Early A must commit now Expected: 5 But was: 4 |
| P04 | P04_EscapeNear | RED | Early A must commit now Expected: 5 But was: 4 |
| P04 | P04_EscapeResult | RED | Early A must commit now Expected: 5 But was: 4 |
| P04 | P04_NoEscapeRetry | RED | Early A must commit now Expected: 5 But was: 4 |
| P05 | P05_PriorEarly | RED | Drop 11 must commit on the early press frame Expected: 11 But was: 10 |
| P05 | P05_PriorExpiry | GREEN | Passed |
| P05 | P05_PriorHit | RED | Expected: less than or equal to 88.129999999999995d But was: 88.134000000000015d |
| P06 | P06_HeldReload | GREEN | Passed |
| P07 | P07_Layout | GREEN | Passed |

- SIMULATED-INPUT zone mode=expiry frames=5340 left=83 right=10
- AUTOMATED GameView 506x372 scale=0.3953125 offset=(0.00, 43.69)

P07 checks basic geometry in the current Game view. Three-aspect layout, contrast and flash-budget evidence belong to later gates. No G3 repeat, packaging, S lane or owner acceptance is claimed.

## Local capture index

The following hashes identify local files produced during this run. Stale files from earlier selections are excluded.

| File | Bytes | SHA-256 |
|---|---:|---|
| early144.csv | 128 | a3dcde44257e29bd2b7b5017a4d1ede56affaca8bc03d13b6736e4e516939636 |
| early144.png | 21067 | 963a281d51e3b13bc6ea8041039bd9f0009528100e5235bc6ea8af540619834b |
| early30.csv | 130 | 39ee649220008a080b83d450c1dad0601fe9230a874717b926f5d90ee180c8a7 |
| early30.png | 21126 | cf9a090fc72345d0aa8724143ae50b78ba87db6b1eef81c62859cbc5559c1df0 |
| early60.csv | 130 | 766dacd1a821f18bcae2523bd9a427012112a52b93b23597af4295821d0ca76e |
| early60.png | 21067 | 963a281d51e3b13bc6ea8041039bd9f0009528100e5235bc6ea8af540619834b |
| hit60.csv | 126 | 552d071cd0acf5b96a57004c3852359ce41b049bb098c3290dc01bde9f5ff97b |
| hit60.png | 18953 | dfcb0fad2fe8c86dff60475b357d29f40de669eb82bba0ceeebe00e29ffda0d9 |
| layout.png | 21200 | b6e5bcc575c301a193390162b825455e3d81b32c5bfa760306f1401ed8aa8527 |
| seam-early.csv | 3583 | 4c71ae199ca989a15c533bff372ec8c96398dc0aee67fa195a927871da592128 |
| seam-expiry.csv | 44878 | 73a6b4fd87bfb405ccaca5df4bf1c0305200196a9214cbfb52647ce9d8186785 |
