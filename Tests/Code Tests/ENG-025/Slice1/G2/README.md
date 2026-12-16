# ENG-025 • G2 | Slice 1

16 December 2026 • Unity 6000.7.0f1 • VERIFIED-BY-CODEX

Runtime source commit 6a5c365f76ff61f985466e22383e0a1679303bc4. Only Battle.cs, Stage.cs and Panel.cs changed in the implementation. The test source is identical to R2b. The new early-commit rule preserves Open, strict expiry, existing scoring and the DSP clock. The idle hint waits for the committed marker to finish. The match clock remains visible.

## How to read these results

RED and GREEN are Unity assertion outcomes. EditMode uses synthetic time. PlayMode uses the Unity Input System. Neither establishes PHYSICAL keyboard behaviour. During the seam scripts the test compares the centre of each unresolved marker against the inclusive virtual x range 600–680 and checks agreement with Open at the same sampled time. Committed traversals stay ineligible. A second read detects an unstable DSP sample, never supplies the comparison value. Position and label timing during traversal use the stored visual timestamp. This checks sampled logical geometry, not rendered pixels or hardware latency.

## s1edit • AUTOMATED / MODEL

[s1edit-639330604609634036](s1edit-639330604609634036.xml) • 2026-12-16 23:27:41Z to 2026-12-16 23:27:41Z • 12/12 passed

| ID | Method | Result | Observation |
|---|---|---|---|
| A01 | A01_LeadInclusive | GREEN | Passed |
| A02 | A02_BeforeLeadHeld | GREEN | Passed |
| A03 | A03_DoubleEdges | GREEN | Passed |
| A04 | A04_NoRescue | GREEN | Passed |
| A05 | A05_NoRepeat | GREEN | Passed |
| A06 | A06_HeldAcrossApproachAndSeam | GREEN | Passed |
| A07 | A07_Gaps | GREEN | Passed |
| A08 | A08_StrictExpiry | GREEN | Passed |
| A09 | A09_TerminalEarly | GREEN | Passed |
| A10 | A10_SeamOwnership | GREEN | Passed |
| A11 | A11_FrameGrids | GREEN | Passed |
| A12 | A12_Contract | GREEN | Passed |

- MODEL target=7.5 inclusive=7.3500000000000005 outside=7.35
- MODEL target=7.5 inclusive=7.6499999999999995 outside=7.65

## s1play • AUTOMATED / SIMULATED-INPUT

[s1play-639330604679434553](s1play-639330604679434553.xml) • 2026-12-16 23:27:49Z to 2026-12-16 23:38:03Z • 13/15 passed

| ID | Method | Result | Observation |
|---|---|---|---|
| P01 | P01_Early144 | GREEN | Passed |
| P01 | P01_Early30 | GREEN | Passed |
| P01 | P01_Early60 | GREEN | Passed |
| P02 | P02_Hit | GREEN | Passed |
| P03 | P03_Cues | RED | Expected: less than or equal to 88.129999999999995d But was: 88.134000000000015d |
| P04 | P04_EscapeEarly | GREEN | Passed |
| P04 | P04_EscapeEdge | GREEN | Passed |
| P04 | P04_EscapeNear | GREEN | Passed |
| P04 | P04_EscapeResult | GREEN | Passed |
| P04 | P04_NoEscapeRetry | GREEN | Passed |
| P05 | P05_PriorEarly | GREEN | Passed |
| P05 | P05_PriorExpiry | GREEN | Passed |
| P05 | P05_PriorHit | RED | Expected: less than or equal to 88.129999999999995d But was: 88.134000000000015d |
| P06 | P06_HeldReload | GREEN | Passed |
| P07 | P07_Layout | GREEN | Passed |

- SIMULATED-INPUT early144 fps=142.83 pulse=0.154958 label=1.450667
- SIMULATED-INPUT early30 fps=29.99 pulse=0.166668 label=1.472000
- SIMULATED-INPUT early60 fps=59.95 pulse=0.150075 label=1.450667
- SIMULATED-INPUT hit60 fps=59.97 pulse=0.150084 label=1.450667
- SIMULATED-INPUT zone mode=early frames=5410 left=74 right=0
- SIMULATED-INPUT zone mode=expiry frames=5409 left=84 right=9
- AUTOMATED GameView 506x372 scale=0.3953125 offset=(0.00, 43.69)

P07 checks basic geometry in the current Game view. Three-aspect layout, contrast and flash-budget evidence belong to later gates. No G3 repeat, packaging, S lane or owner acceptance is claimed.

## Local capture index

The following hashes identify local files produced during this run. Stale files from earlier selections are excluded.

| File | Bytes | SHA-256 |
|---|---:|---|
| early-action.png | 18203 | 43fa6449b5ef9fe2319b6ecdf57817d70f23217c179d25163b3afce9b275056d |
| early-fresh.png | 18257 | da6309971a00323ec15f49f229154bb0025dc02e3ca56fb679c2bffcc6afc923 |
| early-menu.png | 20228 | 8b7f9da74e2beadc0087fc929e984584c3bfa9208c86228c9cfa98e2740f089e |
| early-terminal.png | 18205 | c22f58989c2bee580171c494bf47d0a86e02d41b71d753d6a7939a185af63a8b |
| early.csv | 8369 | 752bae16b41d72d288dfeb14f7064c3fe7629b9e3764b2802cf32db02d802fdd |
| early144.csv | 38202 | 1b711da5d06048451279bf03430189543501a635d4e31bc0bc8463022095503e |
| early144.png | 17339 | f88b8f74cc2d5cb7987b21b14d9d375cbe71055368614e054a3f30ba085945b8 |
| early30.csv | 8119 | 4db817d549a5dc395d795149ec4a921e2f5d8c9f4944b402dcd74206d58738c7 |
| early30.png | 17348 | d7a28db212dd485f0c028eee065eac77a9f5153c87a550f24eb3d0f805d0ab22 |
| early60.csv | 16321 | 2f281fdac1e05811390e539d82e785c9a77812c054daa71a89f751ebe15e6369 |
| early60.png | 17347 | 105f60b3a80c2075919ad193bbd7e4e9113d5e62dd4f0b45b7bf908a646f97f2 |
| edge-action.png | 16567 | 799d5d80e2c372984c1d0e45ccb2f481fa47632de867fe6c1e1f0c57f48162ca |
| edge-fresh.png | 18257 | da6309971a00323ec15f49f229154bb0025dc02e3ca56fb679c2bffcc6afc923 |
| edge-menu.png | 20228 | 8b7f9da74e2beadc0087fc929e984584c3bfa9208c86228c9cfa98e2740f089e |
| edge-terminal.png | 18205 | 4bc4af859d7c5bbf9301cbd0e9f078662856fd364c2af0e025aa7ebc799d4b94 |
| edge.csv | 25035 | 0aaa4549b1fd3bc39bbb39f63580f9ec53e4190b7343f41b4099247db86514ca |
| hit60.csv | 9189 | 2fdd4f3ece0dfb7cf3e01819ee64fb738c152fae2a0f6eb5922497554b5b121b |
| hit60.png | 16450 | 0169593c98f8e473cc0be1f6bec0c16f4fbc406a11e90efdc59423d68093597d |
| layout.png | 18257 | da6309971a00323ec15f49f229154bb0025dc02e3ca56fb679c2bffcc6afc923 |
| near-action.png | 3230 | cd4757e9bf8a2f89ee0c39c974b9456f61b3dc3ec9e0a81d797278b768f0bac0 |
| near-fresh.png | 18257 | da6309971a00323ec15f49f229154bb0025dc02e3ca56fb679c2bffcc6afc923 |
| near-menu.png | 20228 | 8b7f9da74e2beadc0087fc929e984584c3bfa9208c86228c9cfa98e2740f089e |
| near-terminal.png | 18205 | 4bc4af859d7c5bbf9301cbd0e9f078662856fd364c2af0e025aa7ebc799d4b94 |
| near.csv | 24806 | 570f8bdc709aedd856cdf2716c5b2d1483aa4c6d299d1d1ceb8eb4b6e47f72e2 |
| result-action.png | 3230 | cd4757e9bf8a2f89ee0c39c974b9456f61b3dc3ec9e0a81d797278b768f0bac0 |
| result-defeat.png | 21125 | 02474811c5ab385a7206557a10480311595f4fc671c2ced7e389d874da4f6164 |
| result-fresh.png | 18257 | da6309971a00323ec15f49f229154bb0025dc02e3ca56fb679c2bffcc6afc923 |
| result-menu.png | 20228 | 8b7f9da74e2beadc0087fc929e984584c3bfa9208c86228c9cfa98e2740f089e |
| result-right.png | 16567 | 799d5d80e2c372984c1d0e45ccb2f481fa47632de867fe6c1e1f0c57f48162ca |
| result-terminal.png | 18205 | 4bc4af859d7c5bbf9301cbd0e9f078662856fd364c2af0e025aa7ebc799d4b94 |
| result.csv | 24141 | d596fa986aa87891d536368a75ff38976bbdbc2cb20a0a7c6475f904a6439543 |
| retry-action.png | 3230 | cd4757e9bf8a2f89ee0c39c974b9456f61b3dc3ec9e0a81d797278b768f0bac0 |
| retry-defeat.png | 21125 | 02474811c5ab385a7206557a10480311595f4fc671c2ced7e389d874da4f6164 |
| retry-fresh.png | 18257 | da6309971a00323ec15f49f229154bb0025dc02e3ca56fb679c2bffcc6afc923 |
| retry-right.png | 16567 | 799d5d80e2c372984c1d0e45ccb2f481fa47632de867fe6c1e1f0c57f48162ca |
| retry-terminal.png | 18205 | c22f58989c2bee580171c494bf47d0a86e02d41b71d753d6a7939a185af63a8b |
| retry.csv | 25105 | 13e6c0f245a61dff76a2825505b1b4afdc4a93b706b4c6c99579f0017d0a60ac |
| seam-early.csv | 44953 | e0263aa45b1c9e44b38b7096a47944281728696b70065aa0b7a80eed5c7fa9e3 |
| seam-expiry.csv | 44878 | 082a6f277c0ae58c91768259b4db81b69023c565ba5aff18ce01c93cb248bb37 |
