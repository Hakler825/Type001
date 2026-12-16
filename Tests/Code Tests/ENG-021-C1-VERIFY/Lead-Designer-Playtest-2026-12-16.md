# Type001 • Lead Designer playtest feedback

16 December 2026 • Signed off by Brandon, Lead Designer

## Owner-reported observations

Brandon confirmed that he played the standalone Windows executable. These PHYSICAL observations are owner-reported and separate from the simulated T021-23 investigation. The exact archive SHA-256 remains unconfirmed, so this record does not establish G0 for a specific distribution.

- Hits showed green and misses showed red as intended.
- W and S moved the menu selection up and down. Enter activated gameplay, options and exit.
- Escape worked as expected for backing out and exiting.
- Brandon approved the remaining experience subject to the two concerns below.

## Requested changes

1. Prevent repeated A presses from giving the player multiple chances at a drop. Only a press inside the target should earn green feedback. Missing the target should give red feedback.
2. Hide only the NEXT DROP countdown that tells the player when to press A. Keep the overall match clock visible. Preserve the moving meter, target box and underlying timing.

## Engineering interpretation for review

SOURCE-READ of Battle.cs and Stage.cs on main at `dd8d48589094b31f6675d7b722845d1cf97a2bfe` found that an early press earns no points and consumes no attempt. A fresh press after release can still score within ±150 ms. Holding A across the boundary does not by itself earn a hit. This explains the opportunity to mash without establishing that every sequence will succeed.

Proposed rule pending confirmation — once the marker starts moving toward a target, the first A press commits that drop. An early press locks in one miss. Further presses cannot change it or add penalties. No press by window close also counts as one miss. Ignore inputs between traversals. Preserve existing timing for subsequent drops.

No gameplay or display changes were applied. No gate or corrective action was closed.
