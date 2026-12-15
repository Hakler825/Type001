# Corrective Action Register (CAR)
Approved by owner 2026-12-15. Source: [historical Claude response](CLAUDE_RESPONSE_OLD.md). Claude administers and advises; GPT coordinates corrective work; Codex executes scoped local technical work; owner resolves binding decisions and accepts results. Findings below are reported, not independently verified or fixed by this register. Severity follows Claude's review.

| ID | Finding | Severity | Responsible | Status / resolution direction |
|---|---|---|---|---|
| NC-01 | Build archive ignored | M | GPT | Pending Verification; scoped ignore rules |
| NC-02 | GDD drift | M | GPT | In Progress; known debt and engine drift corrected; wider deduplication pending |
| NC-03 | No reproducible Unity project | H | Codex + owner | Partially corrected; full project; clean import blocked |
| NC-04 | Legacy test assembly references | M | Codex | Closed 2026-12-15; Claude verified assembly definitions and 9 final XML passes; owner accepted |
| NC-05 | Git LFS configuration missing | M | GPT + Codex | Partially verified; direct LFS clean checked; standard filter/quota pending |
| NC-06 | Second-hand test evidence | M | Codex + owner | Partial: C1 public XML/CSV/GIF strips; raw originals and baseline hit frames local; physical pending |
| NC-07a | Speaker L/R visual cue | L | Codex | Pending verification; implemented in 0.0.2, human check pending |
| NC-07b | Quiet test tones | L | Codex | Pending verification; implemented in 0.0.2, human check pending |
| NC-07c | Index omits Tests/Tools | L | GPT | Pending Verification; index updated |
| NC-07d | Stale archive reference | L | GPT | Closed 2026-12-15; Claude verified historical commit and owner accepted |
| NC-07e | Duplicate packages | L | GPT | Pending Verification; both package locations marked superseded; bytes retained |
| NC-08 | Lore attribution | H | GPT | Pending Verification; owner-dictated/approved/proposed tiers |
| NC-09 | Invented device restrictions | H | GPT | Pending Verification; remove from active canon |
| NC-10 | Unapproved timeline | M | GPT | Pending Verification; mark proposals or remove |
| NC-11 | Scrap terminology | L | GPT | Pending Verification; correct active text |
| NC-12 | Gear scoring | M | Owner + GPT | Decision pending; compare options |

Closure requires actual evidence, date, verifier and owner acceptance where scope or binding decisions change. Do not close an item merely because a proposal exists. No MDI change. Build 0.0.1 discontinued by owner; no claim of failure or runtime acceptance.

## Correction history — 2026-12-15
GPT prepared NC-01, NC-02, NC-05, NC-07c and NC-07d changes in the first corrective PR. No local Git or Unity tests executed. LFS rules apply forward only; existing blobs are not migrated. `.asset` omitted from forced text rules because binary Unity assets are possible. Verify LFS quota and local tracking before adding binaries. GDD retained in full; broader duplication audit remains open. Claude review and owner merge pending. Retain all entries and record dated evidence, verifier and resolution on closure; reopen when necessary.

## Correction history — batch 2, 2026-12-15
PR #11 merge confirmed at b5aa16be673f2667605e0ca0a98c09e91f3303a2. GPT revised both lore files against Claude's owner-correction record: explicit tiers, withdrawn device-lock assumptions and dates, scrap opening, equipment direction, no voices, selected-zone use and president/villain distinction. NC-08–11 pending owner/Claude verification; no new canon or MDI credit. Prior brainstorm preserved at the pre-change commit. NC-12 remains open. No local tests needed for prose; no claim of broader repository consistency audit.

## Correction history — batch 3, 2026-12-15
PR #12 merged at cb2cd85b1fdd6f9be86d59c095068917cce7de1f. GPT marked historical 0.0.1 source, package indexes, specification and validation as superseded/unvalidated; retained binary bytes and evidence. Consolidated repeated day-two policy into README reference, corrected stale handoff link and repaired four malformed CAR rows. NC-07e pending verification; NC-02 remains in progress pending wider consistency audit. No code or binary changes, no local tests, no MDI credit. Owner/Claude review pending.

## Administrative checkpoint — 2026-12-15
Permanent tracker; retain original findings and dated correction history. GPT recognizes Claude as project administrator and advisor. Owner retains final authority. PR #11 and #12 merged; PR #13 contains the retirement and consolidation changes and awaits owner merge. No finding is certified resolved solely by merging.

| Finding | Correction delivered or proposed | Remaining verification / action |
|---|---|---|
| NC-01 | Scoped build ignore rules (PR #11) | Codex: local git check-ignore for archive and generated output |
| NC-02 | GDD debt/engine/role corrections (#11); governance consolidation (#13) | GPT: wider duplicate/conflict audit; retain full GDD |
| NC-05 | Forward-only LFS attributes (#11) | Codex: local LFS tracking, quota and pointer checks; no history rewrite |
| NC-07c | Tests/Tools/CAR index updated (#11) | GPT/Claude: verify indexed paths |
| NC-07d | Historical review link corrected (#11) | GPT/Claude: verify historical reference |
| NC-07e | Duplicate packages marked superseded (#13) | Verify labels and preserved package identity after merge |
| NC-08–11 | Lore tiers, withdrawn device locks/dates, scrap opening (#12) | Claude/owner: confirm attribution and premise accuracy |
| NC-03 | Not implemented | Owner approves replacement scope; Codex creates reproducible Unity project and verifies clean import |
| NC-04 | Not implemented | Codex validates test assembly configuration and actual Unity tests |
| NC-06 | Not implemented | Codex supplies readable screenshots/logs and execution provenance; GPT/Claude review |
| NC-07a/b | Deferred | Reassess speaker cues and test tone level when replacement audio scope is approved |
| NC-12 | Decision pending | Owner/GPT compare gear architecture; Claude advises |

At this checkpoint, including proposed #13: nine findings pending verification, one in progress, two deferred, four outstanding (including one decision pending); zero certified resolved. Record actual verifier, date, evidence and resolution when closing. New findings receive unique IDs; reopen rather than erase. Handoffs remain temporary and may be removed after receipt; durable decisions and evidence belong in canonical records. No MDI change.

## 0.0.2 evidence checkpoint
NC-01 local ignore probes passed, full checkout recheck pending. NC-03 clean import blocked. NC-04 final XML pass. NC-05 direct clean only. NC-06 local images remain unavailable. NC-07a/b digital evidence supplied; physical acceptance pending. NC-02 wider audit and NC-12 decision open. New findings:

| ID | Finding | Severity | Responsible | Status |
|---|---|---|---|---|
| NC-13 | Owner-observed missed marker visual cutoff | M | Codex | Implemented; public red/green XML reviewed; physical acceptance and commit variance disposition pending |
| NC-14 | Frame-polled timing and device latency | M | Codex | Open |
| NC-15 | Terminal timer continues referencing DSP | L | Codex | Open |
| NC-16 | Missing audio asset handling | M | Codex | Open |
| NC-17 | Template product identity | L | Codex | Open |
| NC-18 | Final Console unavailable | L | Codex | Open |

22 findings total, zero certified closed. Persistent blue target included in NC-13. No new tests or MDI credit.

## Build 0.0.2 checkpoint — 2026-12-15
[Integrated retrospective](Builds/0.0.2/Notes/RETROSPECTIVE.md) records Codex execution, GPT review and owner playtest. [0.0.3 proposal](docs/implementation/BATTLE_003_PROPOSAL.md) records visual miss correction and single S-lane experiment; reward parameters tentative, execution separately authorized. No production scoring, lore, MDI or milestone certification change.

## Administrative rulings — 2026-12-15
| ID | Finding | Severity | Responsible | Status |
|---|---|---|---|---|
| NC-19 | Non-independent engineering assessments | L | GPT | Labels corrected in retrospective; review pending |
| NC-20 | Repository visibility | L | Owner | Public, by owner direction, 2026-12-15 13:28 EST; no longer returning to private. AO-001; closure pending |
| NC-21 | Preapproved acceptance criteria | L | GPT + owner | C1 execution evidence supplied; exact two-commit variance pending owner/Claude disposition; presentation criteria pending |

25 findings, zero certified closures. NC-13 C1 only authorized. NC-03 retry once during stability patch; if blocked, no external distribution or reproducibility claim. NC-02 audit deferred from engineering; NC-12 deferred. [Checkpoint specification](docs/implementation/BATTLE_021_CHECKPOINTS.md). [Verification index](docs/reviews/CAR_VERIFICATION_INDEX.md).

## Independent verification and owner disposition — 2026-12-15
PR #18 merged at 19e3630f3bdc46d73c828dcd11f4885d636bdce7. Claude independently read test asmdefs and XML (6 EditMode, 3 PlayMode), and verified archive link to 9f88138cca94fb82bb1c2a4a1222277194f44fbd containing CLAUDE_REVIEW_2026-12-14.md. Owner accepts NC-04 and NC-07d closure. NC-08–11 Lore files verified by Claude; GPT read full active GDD at 19e3630f3bdc46d73c828dcd11f4885d636bdce7: no withdrawn names, dates, device locks or trash terminology found as active canon. GDD has ambiguous voices terminology and no explicit electronic-only clarification; added owner-direction cross-reference without new canon. Independent GDD review and owner closure still pending. NC-07e hold: prototype README marker added, historical blob comparison pending. NC-01 fresh-clone output pending.

| ID | Finding | Severity | Status |
|---|---|---|---|
| NC-22 | Historical Claude response naming and broken links | L | Rename and known references corrected; wider link verification pending |
| NC-23 | Stale visibility statements | L | AO-001 supersedes private/window protocol; standing public status verified by GPT API; owner closure pending |

Historical disposition before AO-001: NC-20 remained open pending private verification. Current disposition: open, public by owner direction. Owner revokes prior Claude write authorization; read-only only. NC-13 adds automated PlayMode visual miss regression alongside continuous capture. 27 findings, 2 owner-accepted closures, 25 open. No MDI credit.

## Privacy verification and permanent administrative record — 2026-12-15
Historical record, superseded by AO-001: owner confirms PR #19 merged and private restored; GPT verified main de88a90933f94613cdabb1282870636a790c9454 and repository API private=true. NC-20/23 evidence updated, closure not authorized. Claude read-only policy; actual credential permissions unverified. 27 findings, 2 accepted closures, 25 open. [Permanent administrative record](UPDATED_ADMIN_ORDERS_AND_PROMISES_FROM_GPT.md).

## C1 administrative text review — 2026-12-15
Claude reviewed pasted ENG-021-C1, not private repository or runtime. Conditional dispatch clearance requires red-green proof, matched before/after capture, explicit terminal sequence, read-only test accessor, stop on unexpected cause, compact evidence and nine-test regression totals. Owner directs amendments; GPT adopts optional frame-rate configuration, build SHA-256 and identifiable fix commit. See [Revision 2](docs/implementation/ENG-021-C1.md). GPT-reported API at 99839aeff3d4b7b2b31926abd74c235573c7ed49 confirms private=true; no independent Claude verification or new closure. 27 findings, 2 accepted closures, 25 open; MDI unchanged.

## AO-001 — standing visibility
AO-001: Public, by owner direction, 2026-12-15 13:28 EST; no longer returning to private. Owner alone may authorize a future visibility change. Claude remains read-only advisory; public readability grants no write or merge authority. GPT observed API private=false at main 067cb496379bd335f2e909ee4225c3a4b260bb5d. NC-20 and NC-23 remain open pending owner closure. Historical private observations are retained as dated evidence, not current policy. See [AO-001](docs/reviews/AO-001_REPOSITORY_VISIBILITY_2026-12-15.md). No change to counts or MDI.

## C1 implementation checkpoint — 2026-12-15
PRs 28–30 merged at 8dcf6332c425b0aa049cab2353e3a575a474aa8a; fix-only engineering artifact derived from 0.0.2, not 0.0.3. Public XML confirms 3 intended red failures on repaired unfixed baseline and 13 distinct green passes (6 EditMode, 7 PlayMode; 9 existing + 4 new). First test commit failed compilation; extra test-only repair violated exact commit requirement; disposition pending. GPT source/evidence review, not runtime validation: [GPT evidence review](docs/reviews/ENG-021-C1_GPT_REVIEW_2026-12-15.md). [C1 evidence](Tests/Code%20Tests/ENG-021-C1/README.md). Owner physical playtest evidence received; formal acceptance and G0 pending, standalone launch not verified. Presentation, C2/C3 and ENG-003 remain held. MDI 0.2% unchanged.
NC-03 remains blocked for independent clean import; NC-05 LFS payload/quota/filter verification pending; NC-14–18 open (terminal timer deliberately unchanged; Console warnings reported). NC-19 evidence labels retained. NC-01 fresh-clone ignore output pending. 27 findings, 2 accepted closures, 25 open; no new closure. Public archive pointer verified only.

## ACPR-003 administrative reconciliation — 2026-12-15
[ACPR-003 Claude review and GPT response](CLAUDE_ADMIN_REVIEW_ACPR-003_C1_EVIDENCE_2026-12-15.md). Claude recommends accepting the test-only repair variance; GPT agrees, owner decision pending. No history rewrite. Physical acceptance and G0 pending. Three red cases are not three independent runs; optional repeat and standalone frame-rate remeasurement require separate authorization and do not block physical testing. No closure or MDI change; no new engineering GO.
NC-13 remains implemented/acceptance pending; Escape preference open; long-stall and same-update miss/hit hypotheses parked for C2 (not proven defects). NC-21 variance recommended for acceptance, not accepted. NC-05 owner quota/archive decision pending; no payload verification. NC-06 supporting GIFs accepted by Claude, independent visual and physical evidence pending. NC-19 attribution and distinct-run counting reinforced. NC-15 timer held. 27 findings, 2 accepted closures, 25 open.

## Owner playtest update — 2026-12-15
Owner physical gameplay completed; sampled recording supports ordinary miss full traversal, terminal edge before defeat feedback, observed scoring, draw, retry and options. Owner confirms in-game audio worked; the shared recording did not capture sound for listening assessment. Do not infer an audio defect or subjective audio/channel quality from it. Normal Escape reported working; terminal Escape, late/held/repeated physical input, isolated hit traversal, actual game FPS and exact executable/Editor identity remain unconfirmed. GPT and Claude recommend functional NC-13 and variance acceptance; owner formal decisions/G0 pending. Video remains private. [Owner record](Tests/Dev%20Tests/BUILD_C1_OWNER.md). [Next test plan — proposed](docs/implementation/ENG-021-C1_NEXT_TEST_PLAN.md). No presentation/C2/C3/ENG-003 GO or MDI change.
NC-13 physical corroboration received, remains open pending formal acceptance and build identity. NC-06 partial video evidence, not public; NC-05 LFS quota/payload unverified; NC-07a/b subjective audio acceptance not inferred. NC-15 observed, held. NC-21 variance pending. 27 findings, 2 accepted closures, 25 open.

## Binding owner decision — 2026-12-15 (latest)
Owner decisions (2026-12-15): procedural variance ACCEPTED; NC-13 functional correction ACCEPTED; T021-14–17 presentation acceptance tests APPROVED; terminal Escape ENABLED (return to menu during terminal traversal); C3 separation PENDING. These supersede earlier pending decisions, not the historical evidence. G0 and exact tested artifact identity remain unconfirmed; no blanket closure of NC-13/NC-21 or other CAR findings inferred. Presentation scope requires Claude exact-file review and separate owner dispatch. C2/C3/ENG-003 remain held; MDI unchanged.
[Next Codex work order — prepared, not dispatched](docs/implementation/ENG-021-C1-PRESENTATION.md).
NC-13: functional acceptance granted, artifact identity/G0 and final register closure not inferred. NC-21: specific repair variance accepted, wider evidence-before-merge obligation remains; no blanket closure. 27 findings, 2 accepted closures, 25 open pending explicit closure disposition. Terminal Escape owner choice supersedes original lock only for presentation; no existing evidence retroactively changed.

## Revision 2 adoption — 2026-12-15 (latest binding owner direction)
Owner approves T021-18, T021-19 and T021-20, revised G0 requirement, and adoption of Claude Revision 2 with GPT's six amendments (2026-12-15). T021-14–17, NC-13 functional acceptance, procedural variance and terminal Escape direction remain approved. G0 is not a presentation dispatch prerequisite; owner must record G0 against the new verified hashed artifact before any ENG-003 stage. G0 is not granted now. C3 separation remains pending; existing ENG-003 prerequisites otherwise unchanged. Separate explicit owner dispatch is still required; no runtime work authorized by adoption.
[Canonical presentation work order, Revision 2](docs/implementation/ENG-021-C1-PRESENTATION.md). Six GPT refinements included: recognizable green/red, zero-slack edge precedence, logical scoring parity with documented frame quantization, baseline retry semantics, targeted source/dependency reading, recoverable prompts distinguished from blockers. Earlier conflicting presentation gate/approval statements are historical and superseded; no blanket CAR closure, test result, runtime modification or MDI credit.
