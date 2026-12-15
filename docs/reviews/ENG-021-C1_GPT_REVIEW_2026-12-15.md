# ENG-021-C1 — GPT evidence review, 2026-12-15
Status: merged implementation, acceptance pending. Not 0.0.3. Reviewed main 8dcf6332c425b0aa049cab2353e3a575a474aa8a, tree 2938294b1dc68b29e0a684ac75cd2fb39023d5e5; Codex detailed report and Claude ENG-003 Revision 1 draft supplied by owner. GPT inspected repository inventory (untruncated), Stage.cs, Panel.cs, public red/green XML, summary, hashes, compile failure, C1 README and original 0.0.2 archive pointer/manifest. No Unity execution, physical input, audio listening, raw local evidence or ZIP payload inspection by GPT.

## Findings
- PR28 test-only 3079c1767df4ff836593ba81822ae194fa8fcea9 failed CS0103. PR29 test-only repair 3584ebc2f06485d87cf4c7a71bf93461feb2be7b produced corrected unfixed baseline dfc671cbf3d38a22cf44eaaf258fc1907918a765. PR30 fix 403b5b4fd0d28e780f38d1da6c14bcc0db492d3b merged at reviewed main. Three intended red failures in public XML, then 7 PlayMode + 6 EditMode passes, 13 distinct tests, 4 new. Exact two-commit/first-commit-red requirement not met; owner and Claude disposition pending. Do not rewrite history. Earlier cleanup failure and isolated rerun retained.
- Source confirms retained missed target, ordinary Deck.Time traversal, terminal visual-only unscaled clock anchored to resolution, logical defeat/input lock, edge frame before result controls; successful-hit early reset retained. Existing HIT/MISS text already present; no new flashes/labels. Timer still references Deck.Time. Battle/Deck not claimed independently audited in full. Potential edge case for later review: multi-opportunity advancement under a long stall retains only last missed index; not demonstrated as a defect; no scope expansion.
- Codex reports MCP no_unity_session, licensed Editor UI fallback, reused import, batch licensing blocked, existing CS0618 warnings, cleanup error, incidental reserialization excluded. NC03 remains open; fresh independent import not proven. No security weakening reported.
- Python 3.12.10 uv-managed environment, interpreter hash f41189ee84825ffeea37fcea2dd7d3004fafa86458ce4f1243a4be59dc611907; audit/package successful per report; private exact path not published. Public hashes agree as recorded, not recomputed by GPT. Fix-only ZIP 73,653,683 bytes, 213 files, SHA256 ef035ccfd13d4b01817db0ae96603b9ad261ee4928d858c1fbf90e6c09cb19da; EXE 7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54 (same launcher hash as original; does not establish identical game data). Standalone launch NOT RUN; owner explicitly has not tested.
- Original archive Builds/0.0.2/Build 0.0.2.zip is a 134-byte Git LFS pointer, OID f329313f96994fe9479062154b2e991fb4a623e68463044e7198cb1aa85ccf03, declared payload 953,896,026 bytes. Different from historical local ZIP hash fc4e6d3abdcc95bae164d96bc686dfce2e69dd851186aa4e064ba104b95f9e37. Payload availability, contents, actual hash and completeness unverified. Do not replace original manifest or equate archives; no external distribution readiness claim.

## Administrative matrix
| Item | GPT disposition | Evidence |
|---|---|---|
| ADMIN-01 | PASS on repaired baseline; first commit FAIL | Red XML, compile-failure.txt |
| ADMIN-02 | FAIL exact two-commit condition; repair still before fix | PR28–30 ledger; variance pending |
| ADMIN-03 | Source corroborated, baseline reported | Stage/Panel; C1 README/events |
| ADMIN-04 | Reported matched; visual review pending | 16 GIF strips indexed, CSV/summary; frames not inspected |
| ADMIN-05 | Source corroborated; physical pending | Stage/Panel; terminal trace summary |
| ADMIN-06 | Public XML verified 13/13 | Green full/edit XML; 6+3 existing, 4 new |
| ADMIN-07 | Partial | vsync 0; target30 red29.85 green28.67; target60 red59.93 green59.92; target144 red124.21 green98.18; terminal58.84; sustained144 not shown |
| ADMIN-08 | Reported PASS | hashes.txt; Python and PowerShell reported agree; payload unavailable |
| ADMIN-09 | Reported PASS | C1 README/audit/package; Python optional |
No independent runtime certification. Public XML redaction means local raw hashes cannot be verified against normalized public XML. 312 consecutive captures reported; 60/144 CSV only. Original baseline hit captures local. Public GIF evidence retained under original C1 approval; later ENG-003 draft PNG/JPG-only policy not retroactively applied.

## Next gates
G0 pending physical acceptance and explicit owner disposition of variance. Presentation T021-14–17 pending; C2/C3 and ENG-003 stages P/A/B/C/D/E not authorized. Claude draft is planning only: independent replay, Monte Carlo/SVG, audio cross-check, calibration, editable experiment JSON, count-in/S window, B2 +7, paused counter, STATE/token discipline and layout all remain proposals. Reconcile contradictions before authorization: Stage P optional versus later mandatory Python outputs, G1 dependency, state path and P5 script naming, calibration/config parameters, C3 prerequisites; do not treat rough reward counts or break-even simplification as certified simulation. Existing 0.0.3 plan remains controlling. No new gameplay, CAR closure, milestone or MDI change (0.2%, 0/26).
