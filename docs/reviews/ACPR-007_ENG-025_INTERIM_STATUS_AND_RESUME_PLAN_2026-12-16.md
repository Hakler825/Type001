# ACPR-007 — ENG-025 interim status and resume plan (administrative)

**Author:** Claude, Project Administrator (read-only). **Date:** 2026-12-16. **Base:** `main` `de451057978b8d6db1abd77287b6a00d19b73e78` (PR #52).
**Why this exists:** Codex paused on its usage window and GPT was not available. This note records where ENG-025 stands and how it resumes. Claude has no write access to this repository; the owner or GPT commits this file. It is documentation only and changes no gate, CAR, MDI, source or test.
**Evidence labels:** VERIFIED-BY-CODEX (Codex's own report), REPORTED, SOURCE-READ, NOT RUN. Claude ran nothing.

## 1. Status
| Item | Status |
|---|---|
| Work order | FINAL ENG-025 order issued (Slice 1 + Slice 2). GD-1 and GD-2 granted by the owner (REPORTED). G0 **held**. |
| R0 / R1 | 22 distinct existing cases, 44 completed executions, 0 failures (VERIFIED-BY-CODEX, AUTOMATED and SIMULATED-INPUT). |
| R2 (Slice 1 tests-only) | **BLOCKED.** Unity consumed the request, no XML appeared, the Editor stalled. A test-helper defect is the reported cause. Correction commit exists locally, **NOT RUN**. No individual R2 result is credited. |
| Implementation, S lane, HUD, candidate ZIPs | **Not started.** No push, PR, merge, G0, CAR closure or completion credit. |
| PHYSICAL evidence | None for this engagement. |
| Official progress | 0.2 % (unchanged). |
Full detail: [Codex interim report](ENG-025_CODEX_INTERIM_REPORT_2026-12-16.md).

## 2. Administrative findings
- **F-1:** The interim report is accepted as Codex's own status (REPORTED). No credit is given for unfinished work.
- **F-2:** The R2 stall diagnosis is plausible: adding two positive 64-bit double bit patterns before halving can overflow a signed integer and cycle. Codex says the stall location is unconfirmed because no Editor stack was captured. An infrastructure hang is not a behavioral red. All search loops in tests need hard iteration caps.
- **F-3:** The test runner change (about 15 changed lines, including deletions) must be checked line by line: no existing selection may be removed or altered.
- **F-4:** P07 currently captures only the active Game view. Three aspects and the offline contrast/flash checks remain required.
- **F-5:** Audio files reused from local verified copies must never be committed (`Sound/` is outside the allowlist).
- **F-6:** The FINAL order estimates about 2 hours of machine time. The ledger (about 10 minutes per existing regression) suggests **3 to 4 hours** remaining. This is Claude's correction to the estimate.
- **F-7:** Claude's source-read prediction of no conflicts with the 22 existing cases is consistent with R0 and R1, but that is not proof for the changed behavior.
- **F-8:** Claude read the FINAL order against its own draft: five differences (header, GD-2 grant, terminal-defeat ordering sentence, S06/S07 wording, dispatch record). All accepted.

## 3. Owner decisions recorded (REPORTED from owner chat, 2026-12-16 15:59 and 16:06 America/Toronto)
1. Pushing branch `eng-025/slice1` **without a PR** is authorized for Claude's review (scope in the draft resume order).
2. No run-book cuts; the FINAL order run book stands as written.
3. Claude oversees the resume focus; Codex must watch its usage and get the most output for the least usage.
4. Claude was asked to open this PR; the connector denied it (403), so this file is committed by the owner or GPT instead.

## 4. Resume plan (summary; full text in the [draft resume order](../implementation/ENG-025_RESUME_ORDER_RO-1_REV2_DRAFT_2026-12-16.md))
| Gate | Work | Stop-safe output |
|---|---|---|
| G1 | Recover the Editor; run `s1edit` alone, then `s1play`; push `eng-025/slice1` | R2 XML, red/green table, push |
| G2 | Implement Slice 1 (three runtime files only); `s1edit`, `s1play` | green XML for new tests |
| G3 | R3 (new + existing 22), R4 (`s1play` ×3) | XML, FPS, flash/contrast |
| G4 | Slice 1 evidence and **Slice 1 ZIP**, hashes, manifest | ZIP and report to the owner |
| G5 | Slice 2 scaffold (R5) and tests-only (R6) | red/green table |
| G6 | Slice 2 implementation, R7 | green and regression XML |
| G7 | R8, evidence, **Slice 2 ZIP**, R9 | ZIP and final report |
Usage rules: local state file, one blocking wait per run, summaries of 10 lines or fewer, iterate with seconds-long EditMode runs, prove at gates, log window usage at each gate, honor the owner's 150-credit maximum. Claude checks each gate's focus list before the next gate starts.
**Expected reds at G1 (Claude prediction, NOT RUN):** immediate early miss, no rescue, terminal early miss, seam early miss. If any of these four groups has no behavioral red, stop and report.

## 5. Still owner-only
Hash of the previously played ZIP (Q6), the Slice 1 and Slice 2 physical checklists, G0, NC-13, NC-21, C3 separation, the LFS quota check (NC-05), licensing blocker (NC-03).

## 6. Non-claims
No implementation, test result, acceptance, merge, G0, CAR closure, MDI change or progress credit is claimed. Claude remains read-only; the connector's 403 on branch creation confirms it.

## 7. Suggested index entries (for GPT, when available)
Add this file and the two linked files to `docs/phase-1/DOCUMENTATION_INDEX.json` and to the admin record. This change set deliberately edits no existing file.
