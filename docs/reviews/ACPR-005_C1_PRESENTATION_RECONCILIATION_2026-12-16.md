# ACPR-005 — C1 presentation engineering evidence reconciliation
Recorded 2026-12-16; Claude review dated 2026-12-15. Owner requested repository testing-results update. Base be535f6545a4004ac095db4cb30753a260f6a7de. Engineering evidence accepted by Claude, NOT owner physical acceptance. No runtime execution by GPT or Claude, no CAR closure, MDI credit, gate grant or new dispatch.

## Provenance and evidence labels
PR #41 source/tests merged bc3ef814885491e11d812de2382abd1251e0e497; PR #42 evidence merged be535f6545a4004ac095db4cb30753a260f6a7de. Tests 74c305bb6fd24a17cfff998a30c8ede307769082; implementation/build source 893a981ae9a4f8b80a51633ee99f0b95c6eb77ff; evidence 7faef20267f736ecd91fb04a145d9cf5c0b5378a. GPT verified PR merge metadata and read pinned evidence files. Claude VERIFIED-BY-ME means direct repository file/diff read; REPORTED means underlying artifact not reproduced/opened; NOT RUN means no execution; SOURCE-READ means inspection only. GPT VERIFIED-BY-GPT means pinned repository data inspected, not test reproduction. Codex AUTOMATED / SIMULATED-INPUT / MODEL are not PHYSICAL. All three presentation runs share one Editor session.

[Engineering evidence](../../Tests/Code%20Tests/ENG-021-C1-PRESENTATION/README.md) · [Uncompleted owner checklist](../../Tests/Code%20Tests/ENG-021-C1-PRESENTATION/Owner-checklist.md)

## Testing results
GPT directly read all six XML files and verified case counts:
| Suite | Pass | Fail | Disposition |
|---|---:|---:|---|
| Baseline | 2 | 7 | Compiled baseline; Codex reports intended missing-feature failures; GPT verified case counts, not failure causality |
| Run1 | 9 | 0 | 403.849 s |
| Run2 | 9 | 0 | 403.938 s |
| Run3 | 9 | 0 | 403.827 s |
| Edit | 6 | 0 | 0.055 s |
| Legacy | 7 | 0 | 185.716 s |

22 distinct final cases (9 new + 13 existing), 40 passing executions across final runs, not 40 distinct tests. No PY-INT-001 tests included. GPT read events.csv: 93 rows, 93 marked matching, largest absolute recorded timing difference 42.6666 ms. This confirms the recorded comparison, not independent replay or validation of every timing tolerance. GPT read pulses.csv: 78 rows; Codex reports 75 default + 3 override pulses. Timing is sampled state per frame (AUTOMATED/MODEL), not rendered-pixel duration. Claude verified contrast.csv values; GPT read CSV but did not inspect source PNGs. Reported actual composited contrasts: white vs green 5.015:1, red 5.622:1, zone 4.811:1; HIT 14.36:1, MISS 7.686:1.

| Requirement | Codex result / limitation |
|---|---|
| T021-14 hit traversal | PASS automated/simulated |
| T021-15 miss traversal and input protection | PASS automated/simulated |
| T021-16 duration | PASS sampled unscaled state, not pixel timing |
| T021-17 readability | PASS rendered-pixel contrast reported |
| T021-18 Escape | PASS Editor virtual input; standalone keyboard INSUFFICIENT EVIDENCE |
| T021-19 parity | PASS recorded logical comparison; 93/93 rows marked match |
| T021-20 final boundary | PASS automated; seam exception exercised |

Codex reports Windows build, complete extraction, menu/Options/audio test/battle/retry/exit through automated interaction, no player log error matches. Desktop keyboard injection did not visibly leave Options or regular battle; buttons used instead. Unknown whether injection or game caused this; no hardware keyboard claim. Audio loopback is signal evidence, not subjective listening. No independent binary reproduction, clean-import certification or release claim.

## Claude findings and GPT disposition
F-1 medium: identical launcher hash cannot distinguish builds. G0 requires verified ZIP SHA-256, optional gameplay DLL, never EXE alone. Fix-only DLL hash outstanding; ask Codex at next authorized engagement, no code changes.
F-2 medium: standalone keyboard insufficient evidence; owner checklist remains unchecked.
F-3 low: flash sampled state, not rendered duration. Classification clarified above.
F-4 low: same-session repeatability, not independent sessions.
F-5 low: #41 owner-merged before evidence attachment; #42 followed. Preserve variance and request owner disposition; no rewrite or NC-21 closure.
F-6 observation: green/red brightness similarity; labels provide non-colour cue. No new palette task.
F-7 none: Python/PowerShell offline evidence tooling accepted.
F-8 informational: Codex reports no weakened assertions; XML totals independently read by GPT, assertion-level equivalence not independently certified.

## Artifact identity / G0 procedure
Presentation ZIP Type001-C1-FixPlusPresentation-Windows-x64.zip, 73,653,849 bytes, SHA-256 4eba24bc10d00cde9e2b1e8424864c36546b6cf7294e49ad4c4d4eb7de67a06d. Gameplay Type001_Data/Managed/Type001.dll SHA-256 f0777bd01687a15143edac2c6cc6753c9935bd156a76eed9b09420a7489e8286. Fix-only ZIP SHA-256 ef035ccfd13d4b01817db0ae96603b9ad261ee4928d858c1fbf90e6c09cb19da. Both launchers SHA-256 7f9c820919ec26686c2eb043e2c920a0c045c5fe78350df93638f22f1b745f54. These are Codex-reported hashes; GPT/Claude did not hash the complete local distributions. Claude previously matched one executable copy; that match is not build identity. Owner must verify ZIP and play extracted matching distribution before recording G0 against ZIP hash (optional DLL). No G0 granted here.

No-code follow-up for next authorized Codex engagement: verify preserved fix-only ZIP with Get-FileHash, extract to separate location if needed, calculate SHA-256 of Type001_Data/Managed/Type001.dll, record ZIP and DLL hashes and provenance; preserve original archive, report missing/mismatch, no runtime modifications or new phase dispatch.

## Owner decisions outstanding
Run original owner checklist; accept/hold presentation; record G0 against verified ZIP; decide NC-13 and NC-21 and presentation evidence-before-merge variance. C3 separation pending; C2/C3/ENG-003 held. Prior fix-only physical acceptance is not presentation acceptance. Official progress 0.2%; no CAR, MDI, AGENTS.md or CLAUDE.md changes.

## Subsequent evidence reconciliation — 2026-12-16 (GPT source-read, not a new Claude ruling)
Base main `10db40a8870433aedda52fce2fa1a21fecf2d276`. This updates the earlier pending items without rewriting Claude's original review or Codex's evidence. GPT read the merged [VERIFY report](../../Tests/Code%20Tests/ENG-021-C1-VERIFY/README.md), [owner feedback](../../Tests/Code%20Tests/ENG-021-C1-VERIFY/Lead-Designer-Playtest-2026-12-16.md) and PR metadata for #43–46; GPT did not execute Unity, open the archives, reproduce the hashes or observe hardware input. Claude's attached ACPR-005 (dated December 15) is already represented above; it did not assess the later VERIFY delivery.

| Test / procedure | Current disposition |
|---|---|
| T021-21 | PASS — Codex independently derived both ZIP and DLL hashes using PowerShell, corroborated with CPython; each archive has 213 files, 426/426 matched manifests; presentation launch/exit observed. Documentary traceability to 893a981ae9a4f8b80a51633ee99f0b95c6eb77ff, not independent rebuild attestation. REPORTED to GPT/Claude. |
| T021-23 | INSUFFICIENT EVIDENCE — Windows On-Screen Keyboard attempt and separate owner-authorized direct-window retest; no confirmed delivery/timed HIT or Escape response. Nonblocking, not evidence of a game defect. |
| T021-24 (owner acceptance procedure) | PHYSICAL owner-reported standalone green/red and navigation/escape success (#46); exact ZIP SHA-256 unconfirmed; full checklist not completed, terminal-specific Escape not established. Owner requests two changes; no unconditional acceptance. |
| T021-25 (reconciliation procedure) | This record is GPT's source-read update; Claude review, owner dispositions and G0 remain pending. |

Two VERIFY cases only: 1 PASS, 1 INSUFFICIENT EVIDENCE. No additional pass credited for retest, owner play or reconciliation; no re-counting the prior 40 passing executions. The prior 22 distinct automated cases and 40 executions remain unchanged.

### Findings update
- F-1: outstanding fix-only gameplay DLL hash now supplied by Codex: `529d4c477cf1c05c89e818a8e08c63851420d44256904dab527fe6dc44deb4a0`. Both gameplay DLLs 22,528 bytes, different hashes. Both ZIP values match earlier references. Owner must still hash the exact played ZIP with PowerShell Get-FileHash -Algorithm SHA256; presentation reference unchanged. Never G0 by identical EXE alone. Prior NC-13 functional acceptance was on a build of unestablished exact identity; no G0 inheritance.
- F-2: simulated keyboard remains inconclusive; owner reports physical green/red and menu/Escape behavior, without a verified ZIP or complete acceptance checklist. Do not infer all A timing and terminal Escape cases passed. Codex reported nonblocking D3D12 info-queue/shutdown resource diagnostics, not explained; no managed exception or blocking launch failure reported. Display refresh is not player FPS.
- F-5: #41/#42 variance remains explicitly for owner disposition. #44 merged before the later retest commit; #45 contains that retest. Distinguish the separately authorized retest from missing first-PR evidence; no owner variance disposition inferred.
- F-3/F-4/F-6/F-7/F-8: prior classification and limitations unchanged. No new regression rerun, palette work, or assertion-level equivalence certification.

### Owner feedback and readiness
Owner requested prevention of repeated A presses giving multiple chances at a drop, and hiding only NEXT DROP countdown while retaining match clock, target/moving meter and underlying timing. The first-press-commits-drop proposal in #46 potentially changes scoring/input behavior; it is not yet an approved rule or implementation order. Confirm exact behavior, criteria and scope before Codex changes anything. Owner may optionally compare both archives; only presentation ZIP hash is required for matching presentation play. No G0 until owner records exact matching ZIP and full physical checklist, expressly dispositions F-5 and makes fresh acceptance; no checklist item marked passed here.

Before C2 preparation, open items remain: owner C3 separation and NC-13/NC-21 dispositions; reconcile unapproved ENG-003 draft with C2; same-update hit/miss ordering and long stalls reserved to C2; earlier unexplained 144 FPS observation not resolved by presentation about 142 FPS; NC-05 LFS archive/quota check, NC-03 licensing-blocked clean import, local identifying path in PY-INT-001. No new dispatch, CAR/MDI/gate or milestone change; official progress 0.2%.

## ACPR-006 follow-up — owner-supplied Claude review of PR #47 (2026-12-16)
GPT verified that #47 merged at `9a77fb6d4402ceaea606bb226c5e0318136953cb`. Claude reported accepting it as documentation-only after reading the diff and checking relative links by path arithmetic; Claude explicitly did not open the merged files. The review reports O-1, O-4 and O-6 done; O-5 outstanding; O-3 softened to a source-attribution note in VERIFY without moving the owner playtest file. No new gate, CAR or metric disposition. GPT found eight copies of the status paragraph, replaced each with a link to the [root README current implementation](../../README.md#current-implementation), and retained historical records and evidence in place. The 0.0.2 README change is index-only, as noted by Claude. The complete original ACPR-006 order was not supplied in this exchange; this response addresses the quoted review and the recorded open decisions, not a claim of full ACPR-006 compliance.

### O-5 — numbered questions for the owner (GPT proposal; unanswered)

**Design choices before any new input-rule work**

1. **First-press commitment:** Should the first fresh A press during a target's approach commit the attempt, with a correctly timed press earning +5, and an early press locking one miss (−10), even if a later press would have been in the window? GPT recommends yes, to prevent repeated attempts. Alternatively, retain the current early-press-ignore rule (which permits later attempts).
2. **Early miss feedback:** If Q1 is approved, should early A immediately trigger the red/MISS feedback and score change, or lock the failed attempt immediately but display/deduct at the existing miss-expiry time? GPT recommends lock immediately, resolve at existing miss expiry to minimize changes to scoring timing; explicit owner decision required.
3. **Input isolation:** Confirm that later/repeated/held A cannot add penalties, rescue a committed miss or score twice; ignore presses between active traversals; require a fresh press for each next drop. No press by expiry remains one miss. GPT recommends yes. Preserve ±150 ms and the existing marker traversal, 11→12 boundary, schedule and terminal/retry behavior unless explicitly reopened.
4. **Display:** Confirm only the NEXT DROP countdown is hidden; the overall match clock, moving meter, target box, HIT/MISS, scoring and underlying drop schedule remain visible/unchanged as applicable. GPT recommends yes; no other UI or asset work.
5. **Change sequencing:** Should these two refinements be a narrowly scoped, separately reviewed C1 follow-up before final C1 acceptance, or be deferred until after accepting this exact presentation artifact? GPT recommends explicitly defining the scope and regression criteria first; no approval or dispatch inferred by choosing sequencing alone.

**Acceptance and administrative decisions**

6. **Artifact identity:** Can the owner provide the SHA-256 of the exact presentation ZIP used for the standalone playtest (or hash the exact ZIP before a fresh playtest)? Required reference is `4eba24bc10d00cde9e2b1e8424864c36546b6cf7294e49ad4c4d4eb7de67a06d`. Use PowerShell `Get-FileHash -Algorithm SHA256 -LiteralPath ".\Type001-C1-FixPlusPresentation-Windows-x64.zip"` from its containing folder. A mismatch or unknown identity means no acceptance of that artifact. Do not share local paths.
7. **Physical checklist:** After hashing the matching distribution, record every observed item on the [existing owner checklist](../../Tests/Code%20Tests/ENG-021-C1-PRESENTATION/Owner-checklist.md), including terminal Escape and repeated/held/late A; mark any untested item NOT RUN. Does the owner accept or hold the exact verified presentation build? G0 is a separate explicit decision after its prerequisites are satisfied; if the build changes, acceptance must refer to the new artifact as appropriate.
8. **F-5:** Accept the specific #41 evidence-before-merge variance as documented (while retaining the evidence-before-merge rule), or require further corrective action? GPT recommends documenting this instance without weakening the rule or rewriting history. #44/#45 retest sequencing is separately recorded; no automatic variance acceptance.
9. **NC-13:** Close, keep open, or defer the closure decision until hardware checklist and exact played artifact identity are established? GPT recommends defer; prior functional acceptance stands, but the register closure is a separate owner decision.
10. **NC-21:** Close, keep open, or defer while the evidence-before-merge control is demonstrated on a subsequent engineering PR? GPT recommends keep open until the control is evidenced and the owner decides closure.
11. **C3 separation:** Does the owner want C3 kept as a distinct separately authorized checkpoint, or formally reopen the separation decision? GPT recommends distinct checkpoints; C2/C3/ENG-003 remain held.
12. **Remaining prerequisites:** Confirm whether the owner has checked the NC-05 LFS archive quota; if not, leave it open. NC-03 clean import licensing blocker, PY-INT-001 path, ENG-003 draft reconciliation, timing hypotheses, and earlier 144 FPS observation remain open as already recorded. These are not new work authorizations or checklist passes.

Answer by number; partial responses may be recorded as decisions only where explicit, and unanswered items stay open. GPT will prepare a bounded proposal for Claude/owner review if requested after decisions, not issue Codex dispatch. No source, test, CAR, MDI, AGENTS.md or CLAUDE.md change. Official progress remains 0.2%.

### ACPR-006 additions — O-7 (following Claude's review of PR #48; 2026-12-16)

The existing Q1–Q12 numbering is retained. Claude's four gaps below are recorded as additional questions; the suggested answers are GPT recommendations, not owner decisions or scope authorization.

13. **Commit zone and seam (clarifies Q1/Q3):** Should the first-press commitment zone begin when the visible marker starts its full 1.875 s approach (target −1.875 s), or later at a shorter explicitly selected pre-target interval (for example 0.5 s before target)? The ±150 ms hit window stays unchanged unless separately reopened. A press inside the commitment zone but before the hit window locks one miss; after resolution, presses are ignored until the next commitment zone opens. At the drop 11→12 zero-slack boundary, the prior logical edge and next full approach coincide; the next approach has precedence (D8), and a fresh press at that boundary belongs to drop 12 only if its commitment zone has opened; otherwise it is ignored. A held/repeated event must not count for both drops. GPT recommends the full visible approach for clear player-visible rules, with the seam assigned to the next opportunity and no double resolution. The owner may instead choose a shorter zone to reduce accidental early-tap penalties. No timing or scoring changes authorized by this question.
14. **Countdown and timing cues (clarifies Q4):** Besides hiding NEXT DROP, should the window-active `PRESS  A` prompt also disappear (it reveals exact valid timing), and should `FINAL BARS` remain as a non-precise phase label or also be hidden? What should occupy the vacated space: leave it blank, preserve layout with static non-timing text, or use another approved treatment? GPT recommends hiding NEXT DROP and the window-active PRESS A cue if the goal is meter-only timing; keep FINAL BARS only if it conveys general phase rather than exact press timing; leave the space blank without moving other UI. The match clock, marker, zone, HIT/MISS feedback and timing stay intact. Owner must explicitly select each cue and replacement; existing request authorizes no inference that other cues are to be removed.
15. **Artifact sequencing and G0 (clarifies Q5):** Choose either (A) complete the checklist, verify the exact existing presentation ZIP and decide G0 on that artifact now, then separately scope any refinements; or (B) hold G0, authorize a bounded follow-up only after scope/criteria approval, and perform fresh acceptance on the next complete hashed build. A Battle.cs change built into the next distribution (or any other package-changing runtime/UI change) makes the current ZIP hash unsuitable as that new build's G0 identity. Historical acceptance of the old archive, if granted, remains an old-artifact record and does not transfer to changed binaries; any new G0 claim requires the new artifact's hash and applicable fresh acceptance. GPT recommends B if both refinements are required before C1 acceptance; otherwise A preserves a separately accepted baseline. No G0 or follow-up dispatch is inferred.
16. **Future per-lane commitment (S-lane experiment only, low priority):** If one-attempt commitment is adopted for A, should the separately authorized future S-lane experiment track attempts independently per lane (so an A miss/hit cannot consume an S opportunity and vice versa), use a shared attempt lock, or keep S's existing proposed tap model independent until separately decided? GPT recommends lane-local state and explicit handling of simultaneous A/S input, subject to the future S-lane experiment's approved criteria, without adding a new S-miss dominance penalty. This is a deferred design question, not an S-lane implementation or change to C1 scope.

O-8: the historical root README owner-playtest paragraph is attributed to GPT only; no Claude recommendation inferred without an exact source. O-9: GPT inspected merged main at `6e2c702c3df24698e6618c329930ed12d570954e` and confirmed a doubled backslash in Q6; it is corrected to one. All questions remain unanswered. No gate, CAR, MDI, test result or dispatch change. Official progress 0.2%.

## Owner decisions — 2026-12-16

Source: Brandon's numbered chat response to Q1–Q16 after ACPR-006 / PR #49. GPT recorded the owner decisions against main `9f6ca1c55ca3322c1316e28d278a5d33365eb1ce` (PR #49 merged). This section supersedes the unanswered decision status above; the historical questions, prior results and recommendations remain intact. No new test executed; no source changes or dispatch. Owner direction governs planning, not a new implementation work order.

| Question | Owner decision and status |
|---|---|
| Q1 | **A, approved:** first fresh A press in the active commitment zone determines that opportunity. One attempt per drop. |
| Q2 | **A, approved:** an early invalid press immediately applies the existing single miss penalty (−10) and red/MISS feedback, not deferred until expiry. A valid press retains +5 and green/HIT. This changes resolution timing relative to the old baseline; test explicitly rather than asserting unchanged parity for deliberate differences. |
| Q3 | **All approved:** no rescue after commitment, no extra penalties or duplicate scoring from repeated presses, held A cannot automatically hit another drop, fresh press required per drop; between active opportunities ignore input. No-input expiry still produces one miss. |
| Q4 | **Approved:** remove NEXT DROP countdown; preserve match clock, moving meter, target zone, scoring feedback and underlying opportunity schedule. |
| Q5 | **Owner considers C1 testing sufficiently complete at this stage and wants next work directed toward lanes and upgraded presentation, targeting an intermediate 0.0.25 before a full 0.0.3.** Not a formal C1/G0 grant, extra C1-only retesting request, or independent authorization to skip existing gates. |
| Q6 | **Pending:** owner will hash the exact played ZIP later. No owner-derived SHA-256 supplied. |
| Q7 | **Hold G0** until applicable build satisfies checklist and remaining acceptance requirements. No checklist item newly certified. |
| Q8 | **A, accepted:** F-5 (#41/#42 evidence-before-merge variance) accepted as the specific historical exception. Retain evidence-before-merge control; no implied acceptance of other process variances. |
| Q9 | **B and C:** defer NC-13 closure until physical checklist and exact artifact identity established; keep NC-13 open, with further engineering required where outstanding behavior warrants it. Prior functional correction acceptance stands; no closure or separate engineering dispatch. |
| Q10 | **NC-21 stays open.** |
| Q11 | **Yes:** C3 remains a separate checkpoint; no C3 implementation GO, no waiver of existing prerequisite/acceptance requirements inferred. |
| Q12 | Keep unresolved prerequisites open and address in appropriate testing phases. No quota confirmation yet. |
| Q13 | Owner: “If you hit anythings but the center square it's a miss period”. Within an active drop the first press outside the visible target square is a miss; inside the valid target is a hit; one resolution, per Q1–Q3. GPT interpretation for review: full visible unresolved approach rather than a shorter grace zone, while between-drop and already-resolved inputs remain ignored. Exact commitment start and alignment of rendered target with existing ±150 ms window must be specified and verified; no new window width or conflicting seam behavior inferred. At 11→12, honor existing D8 next-approach precedence and never charge one press to both drops. |
| Q14 | **Approved specific directions:** retain PRESS A, FINAL BARS, overall match clock, target zone, moving meter and HIT/MISS feedback. Remove NEXT DROP only; leave no replacement text, tighten spacing/layout to avoid a large empty gap. Owner requests a flashier, more polished visual identity beyond basic UI. Exact art style, assets, effects, layout and scope to be proposed and reviewed; retain legibility, non-colour cues, bounded safe flashes and existing accessibility constraints. |
| Q15 | **B, selected:** hold G0 until refinements are built, packaged, hashed and physically accepted. Current ZIP identity remains historical; new distribution requires new hash and applicable physical acceptance. |
| Q16 | **A, selected:** future A and S lane attempt state independent; no shared commitment lock. Existing S-miss-no-dominance-penalty constraint remains; S rhythm/reward model and implementation are separately held. |

### Next-version direction and gate reconciliation

Owner requests **0.0.25** (literal requested intermediate prototype label, not 0.0.2.5) before full 0.0.3: one-attempt A behavior, immediate invalid-press feedback, removal of NEXT DROP countdown, polished battle UI and lane development direction. No build has been produced or version identity changed. This does not itself authorize code, expanded lane count, D/F, reward implementation, C2, C3, Stage P or ENG-003. Existing G0-before-ENG-003 and patch acceptance gates remain binding unless expressly revised by owner. GPT planning recommendation (not an owner decision): scope A-rule and UI refinements in a bounded first slice for a fresh hashed acceptance candidate; record G0 after required physical checks; then separately review/authorize C2, C3 and the independent A/S experiment as existing prerequisites permit, with 0.0.25 as the intermediate target. If owner wants lanes in a pre-G0 artifact, resolve that conflict with Claude and obtain explicit owner gate decision first. Do not repeat accepted C1 runs without a regression/changed-behavior reason; changed A scoring and UI require targeted red/green tests and regression of protected behavior. No change to prior test totals, CAR closure, MDI or certification. Official progress remains 0.2%.

## Owner follow-up — 2026-12-16 (after Claude review of PR #50)
Claude reported review of PR #50 and the GPT owner decision report, no runtime execution, and requested O-10/O-12 resolution and two owner choices. Owner replied **“1.Both 2.A”** to GPT's numbered options. The original Q9 options (O-10) are A: Close now; B: Defer until physical acceptance and build identity are established; C: Keep open and require further engineering work. Owner chose B and C; NC-13 stays open, closure deferred, targeted further engineering as warranted, not a dispatch or a new closure. Q13 interpretation: Claude concurred with full visible unresolved approach, named tunable commitment start, authoritative ±150 ms, terminal score/visual separation, and seam risk verification. Owner now chooses both polished A rules/UI and the independent S lane as the 0.0.25 target, and chooses to hide PRESS A after a committed miss. GPT interprets “both” as a staged target, not simultaneous pre-G0 lane development or an explicit gate waiver. If the owner intends a lane in the pre-G0 candidate, obtain a separate explicit gate decision with Claude before dispatch. O-12: retain literal 0.0.25 label but flag numeric ordering (0.0.25 > 0.0.3 as SemVer); propose explicit milestone/build sequence and unique candidate identifiers, no change to the actual application version or release tag until approved. See [two-slice administrative proposal](../implementation/ENG-025_TWO_SLICE_ADMIN_PROPOSAL.md). This is planning only, no new runtime work, tests, gate, CAR closure, MDI or dispatch change; 0.2%.
