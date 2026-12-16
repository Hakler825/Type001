# ENG-025 • G1 review only

16 December 2026 · RO-1 rev 4 · R2 before gameplay changes

**VERIFIED-BY-CODEX.** Unity 6000.7.0f1 exported 27 distinct results. Six of twelve model tests and five of fifteen PlayMode tests passed. The 16 failures include one unexpected marker-position assertion. These are pre-implementation observations. No final passes, physical acceptance, G0 or progress credit.

## Provenance and recovery

Local execution lineage from main at dispatch

- Base de451057978b8d6db1abd77287b6a00d19b73e78
- Scaffold 0dbb2217243287bef8628d6cd78afaf54e5c2a86
- Tests c7b272424785364d2b05a7044d476227a5aca968
- Safe midpoint b2f7fc3f297ef014c9a3a0809e562162de4296be
- Tested tree at 1f01115653200c0af4f3955902e2b6ec49cb38c6

The prior request ended without XML and counts as BLOCKED. The [last 20 lines](prior-stall.log.txt) show prebuild setup, without a definitive stall stack. The isolated Editor was reopened after the previous session ended. Both new runs used one recovered session. The prior corrected midpoint is retained. Audit of all 27 methods and shared helpers found one bisection and ten frame waits. Search now fails after 64 steps. PlayMode waits share a 60,000-frame or 115-second per-case limit. Other loops use finite collections or fixed counts. The runner preserves miss, full, edit, presentation and legacy. No G2 runtime changes.

## R2 gate evidence

All four required behavioural reds are present. A01 left index 0 instead of 1. A04 allowed a rescue to 55 instead of locking at 40. A09 stayed Playing instead of entering Defeat. A10 left index 11 instead of 12 at 84.375 s. A03 and A05 also failed on uncommitted early attempts. No absent-API red. RED and GREEN here refer to assertions, independently of HUD colours.

### [s1edit-639330580426942916](s1edit-639330580426942916.xml) · AUTOMATED / MODEL

2026-12-16 22:47:25Z to 2026-12-16 22:47:25Z · 0.0569434 s · 6/12 passed. Redacted XML. Originals retained locally.

| FINAL ID | Method | Result | First failure line or pass |
|---|---|---|---|
| A01 | A01_LeadInclusive | RED | Expected: 1 |
| A02 | A02_BeforeLeadHeld | GREEN | Passed |
| A03 | A03_DoubleEdges | RED | Expected: 1 |
| A04 | A04_NoRescue | RED | Expected: 40 |
| A05 | A05_NoRepeat | RED | Expected: 1 |
| A06 | A06_HeldAcrossApproachAndSeam | GREEN | Passed |
| A07 | A07_Gaps | GREEN | Passed |
| A08 | A08_StrictExpiry | GREEN | Passed |
| A09 | A09_TerminalEarly | RED | Expected: Defeat |
| A10 | A10_SeamOwnership | RED | Expected: 12 |
| A11 | A11_FrameGrids | GREEN | Passed |
| A12 | A12_Contract | GREEN | Passed |

### [s1play-639330580623844190](s1play-639330580623844190.xml) · AUTOMATED / SIMULATED-INPUT

2026-12-16 22:47:44Z to 2026-12-16 22:55:57Z · 493.555148 s · 5/15 passed. Redacted XML. Originals retained locally.

| FINAL ID | Method | Result | First failure line or pass |
|---|---|---|---|
| P01 | P01_Early144 | RED | First approach press did not commit |
| P01 | P01_Early30 | RED | First approach press did not commit |
| P01 | P01_Early60 | RED | First approach press did not commit |
| P02 | P02_Hit | RED | Expected: 632.71112060546875d +/- 1.5d |
| P03 | P03_Cues | RED | Expected: not String containing "NEXT DROP" |
| P04 | P04_EscapeEarly | RED | Early A must commit now |
| P04 | P04_EscapeEdge | RED | Early A must commit now |
| P04 | P04_EscapeNear | RED | Early A must commit now |
| P04 | P04_EscapeResult | RED | Early A must commit now |
| P04 | P04_NoEscapeRetry | RED | Early A must commit now |
| P05 | P05_PriorEarly | GREEN | Passed |
| P05 | P05_PriorExpiry | GREEN | Passed |
| P05 | P05_PriorHit | GREEN | Passed |
| P06 | P06_HeldReload | GREEN | Passed |
| P07 | P07_Layout | GREEN | Passed |

MISSING IDs — none

## Interpretation and remaining coverage

- P01 and P04 stopped at the early-commit assertion, before proving pulse, traversal or terminal routing. P03 stopped at NEXT DROP. A03 confirmed the first lower inclusive double at 7.3500000000000005, then failed on the attempted early miss at 7.35. The upper edge was not reached.
- P02 unexpectedly failed after a successful hit. [Resolution sample](hit60.csv) shows DSP 7.4513333, x=627.022, hit true, score 55 and flash active. The assertion compared x=627.022 against 632.711 ±1.5. The difference corresponds to about 21.33 ms at 266.67 virtual pixels/s. Separate reads of the audio clock and stored marker time may differ. Cause unresolved. Review before G2 without widening judgement.
- P05 PriorEarly is a weak green. It checked classification and handoff but allowed expiry to satisfy the miss. The first recorded index 11 was at 82.6513333 after expiry. It does not prove immediate commitment. PriorHit and PriorExpiry verified their seam paths. P06 exercised simulated held input across retry and menu. P07 checked basic geometry at 506×372 only. Three-aspect capture, contrast and rolling flash checks remain for G3–G4.
- SOURCE-READ. The 80-unit target spans x=600 through 680 around 640. At 128 BPM this corresponds to ±150 ms. The baseline run does not prove visual alignment across that interval. A single successful off-centre hit cannot rule out a mismatch elsewhere.

## Owner thoughts during testing

REPORTED by the owner during G1. The owner observed a miss inside the middle box. A fresh first press anywhere across the entire box should register a green hit. A press before or after the box during the opportunity, or a missed opportunity, should give one red miss. Remove the NEXT DROP section and keep the match clock.

The owner suggested a moving, psychedelic dark cosmic background and a small DJ below the meter at centre, wearing a baggy yellow 1990s shirt, loose blue trousers and a backwards red cap, scratching a record at a DJ table every few seconds. The owner sees this mode as a better fit for solo shows and wants actual battles to feel different. These are design notes for review. No visual additions or battle redesign were implemented.

## Decisions taken

| # | Question | Options | Choice | Why | Reversible by |
|---|---|---|---|---|---|
| 6 | Base | Rebase or retain | Retain local chain | Preserve corrected R2 provenance | Owner-directed integration |
| 7 | Stalled Editor | Reuse or reopen | Reopen isolated checkout | No live isolated window or unsaved scene backup found | Retain session for G2 |
| 8 | Requests | Manual polling or bounded helper | Local uncommitted G1-run.py | One blocking wait per selection, 180/960 s caps, no queue | Remove helper |
| 9 | P02 and P05 | Change or preserve | Preserve evidence | No assertion changes based on results | Review before G2 |
| 10 | Delivery | Branch only or draft PR | Draft for G1 review per subsequent owner request | No merge or implementation | Close draft |

**Hold G2** for Claude review and owner go. No merge. No squash.
