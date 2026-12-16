# Type001 • Lead Designer playtest feedback

16 December 2026 • Signed off by Brandon, Lead Designer

## Owner-reported observations

Brandon reported testing “the current project.” The launch location and exact build hash were not supplied. These are firsthand owner observations relayed to Codex. They remain separate from the simulated T021-23 results and do not establish G0 for a particular ZIP.

- Hits showed green and misses showed red as intended.
- W and S moved the menu selection up and down. Enter activated gameplay, options and exit.
- Escape worked as expected for backing out and exiting.
- Brandon approved the remaining experience subject to the two concerns below.

## Requested changes

1. Prevent repeated A presses from giving the player multiple chances at a drop. Only a press inside the target should earn green feedback. Missing the target should give red feedback.
2. Hide the visible countdown. Preserve the moving meter and underlying timing. Confirm whether this includes the overall match clock as well as NEXT DROP.

## Engineering interpretation for review

SOURCE-READ of Battle.cs and Stage.cs on main at `dd8d48589094b31f6675d7b722845d1cf97a2bfe` found that an early press earns no points and consumes no attempt. A fresh press after release can still score within ±150 ms. Holding A across the boundary does not by itself earn a hit. This explains the opportunity to mash without establishing that every sequence will succeed.

Proposed rule pending confirmation — once the marker starts moving toward a target, the first A press commits that drop. An early press locks in one miss. Further presses cannot change it or add penalties. No press by window close also counts as one miss. Ignore inputs between traversals. Preserve existing timing for subsequent drops.

No gameplay or display changes were applied. No gate or corrective action was closed.
