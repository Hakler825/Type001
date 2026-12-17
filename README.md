# Type001

Owner-approved Unified Foundation 2.0 · pre-production.
A story-driven music-career RPG with actual music creation, live competition and consequential career choices.

## Current implementation

Unity 6.7 LTS remains the initial engine. Build 0.0.1 is superseded and unvalidated; [historical source](Unity/README.md), [scope](docs/implementation/FRONT_END_001.md) and [validation](docs/implementation/FRONT_END_001_VALIDATION.md) are retained. 0.0.2 is the original functional prototype; C1 fix-only and presentation source/evidence are merged. Both local archives have been verified by Codex; the owner's exact played artifact is not established. ENG-025 Slice 1 source and test evidence merged in [PR #54](https://github.com/Hakler825/Type001/pull/54). [PR #59](https://github.com/Hakler825/Type001/pull/59) merged the G3 test-only correction and evidence. The 0.0.25 Slice 1 candidate was delivered privately. **G4 remains held at 60/61 regression executions.** The owner reported successful physical checks and selected the physical-verification route before G0 (Path A). Formal G0 remains held.

## Latest engineering progress — 2026-12-16

| Checkpoint | Status |
|---|---|
| 0.0.2 original | Functional baseline |
| C1 miss-meter correction | Implemented, merged; observed in owner gameplay |
| Fix-only automated tests | 13/13 distinct passes (9 existing + 4 new) |
| Prior fix-only playtest | NC-13 functional correction accepted; exact build identity not established; no CAR closure or G0 |
| Audio | Owner confirms game sound worked; recording not used as audio acceptance evidence |
| Fix-only test-commit variance | Owner accepted (separate from presentation F-5) |
| C1 presentation | Source and evidence merged (#41/#42); Claude accepts engineering evidence only; subsequent owner playtest is recorded, full acceptance pending |
| Presentation automated tests | 9 new cases passed in each of 3 same-session runs; 13 existing cases passed (22 distinct final cases, 40 passing executions; 93/93 recorded logical matches) |
| C1 VERIFY — T021-21 | PASS: both ZIP hashes, both DLL hashes, 426/426 files matched; presentation launch/exit (Codex-reported) |
| C1 VERIFY — T021-23 | INSUFFICIENT EVIDENCE: simulated A/Escape, including retest; no confirmed defect |
| Owner standalone playtest | Owner reports green hits/red misses, W/S, Enter and Escape working; exact played ZIP unconfirmed; full checklist still pending |
| ENG-025 Slice 1 | One-attempt A input and a code-drawn HUD are implemented on `main`. Early presses commit a miss, the match clock remains, and NEXT DROP was removed. |
| F-5 variance | Owner accepts specific #41/#42 exception; evidence-before-merge rule retained |
| G0 / administrative acceptance | Owner selects hold pending newly built, hashed and physically verified refinements; existing ZIP hash and checklist pending; never accept launcher hash alone |
| NC-13 / NC-21 | Open; NC-13 closure deferred, NC-21 stays open |
| Stage P | Held |
| C2 / C3 / S lane | C2 and C3 remain outside ENG-025. Slice 2 engineering is staged after Slice 1 delivery under RO-1 Rev 4. S timing is PROVISIONAL-C2, with separate push authority and owner acceptance pending. |
| 0.0.25 | Slice 1 candidate delivered privately. Owner playtest observations are recorded below. G4 regression follow-up and formal G0 remain pending. |
| 0.0.3 | Not reached |

[Prior fix-only owner record](Tests/Dev%20Tests/BUILD_C1_OWNER.md) · [Presentation evidence](Tests/Code%20Tests/ENG-021-C1-PRESENTATION/README.md) · [Owner playtest checklist (pending)](Tests/Code%20Tests/ENG-021-C1-PRESENTATION/Owner-checklist.md) · [ACPR-005 reconciliation](docs/reviews/ACPR-005_C1_PRESENTATION_RECONCILIATION_2026-12-16.md) · [VERIFY report](Tests/Code%20Tests/ENG-021-C1-VERIFY/README.md) · [Owner standalone feedback](Tests/Code%20Tests/ENG-021-C1-VERIFY/Lead-Designer-Playtest-2026-12-16.md)

[Owner decisions Q1–Q16 and intermediate 0.0.25 direction](docs/reviews/ACPR-005_C1_PRESENTATION_RECONCILIATION_2026-12-16.md#owner-decisions--2026-12-16). C1 testing was considered sufficient by the owner. Formal artifact acceptance remains held.

## ENG-025 test evidence

| Run | Recorded result |
|---|---|
| R0 / R1 | Codex reported 22 existing cases passed on each tree (44 executions before gameplay changes). |
| [G1 / R2](Tests/Code%20Tests/ENG-025/Slice1/G1/README.md) | 11/27 passed on the pre-implementation tree. Both suites completed and reproduced the four required behavioral failures. |
| [R2b](Tests/Code%20Tests/ENG-025/Slice1/R2b/README.md) | 9/27 passed on the pre-implementation tree after test refinements. |
| [G2](Tests/Code%20Tests/ENG-025/Slice1/G2/README.md) | **HOLD.** EditMode 12/12, PlayMode 13/15. `P03_Cues` and `P05_PriorHit` failed the final-edge timing assertion at 88.134 s against an 88.130 s limit. Claude’s measurement-artifact explanation is **MODEL**. The original failing traces are unavailable. |
| [G3](Tests/Code%20Tests/ENG-025/Slice1/G3/README.md) | Corrected PlayMode check 15/15, R3 61/61, R4 45/45. **121/121 executions across 49 distinct cases**, as recorded in the published Codex report. |
| G4 | Candidate and manifest verified. 60/61 executions passed (48/49 distinct). `Walkthrough` failed on late observed input. Codex marked the gate HOLD. |
| [Order 2](Tests/Code%20Tests/ENG-025/Slice1/Order2/README.md) | 198/198 model probes matched the frozen rules. The exact-edge discrepancy was reproduced in diagnostics. The earlier owner-reported inside-box miss remained unresolved by Codex. |

G1, R2b and G2 exercised the same 27-case set across three stages. Published XML supports their counts. G3 covered three Editor window sizes across two aspect ratios. Sampled contrast and flash measurements met the stated limits. G4 added a third aspect ratio in the Editor. Sustained 144 FPS and the isolated legacy rerun remain open. Official weighted project completion is 0.40%.

**Owner playtest — 2026-12-17 (owner-reported PHYSICAL).** The owner reported testing the latest Slice 1 candidate in both the Windows executable and Unity Editor Play mode. Physical A and Escape, menus, navigation and sound worked. Fresh presses across the center square registered hits with green feedback. Pressing A early committed one red miss, with no rescue by mashing. The removed `NEXT DROP` countdown stayed absent. The owner signed off on these observations and selected Path A: continue physical verification before deciding G0, with C2 deferral of the exact-edge finding still pending. The exact played ZIP remains unconfirmed pending the owner-derived hash. The full checklist and formal G0 also remain pending. [Admin review](docs/reviews/ACPR-009_REV2_ENG-025_G4_ORDER2_FULL_ADMIN_REPORT_AND_ORDER3_DECISION_2026-12-17.md).

[Current resume order (RO-1 Rev 4)](docs/implementation/ENG-025_RESUME_ORDER_RO-1_REV4_2026-12-16.md) · [Earlier ACPR-007 recovery record](docs/reviews/ACPR-007_ENG-025_INTERIM_STATUS_AND_RESUME_PLAN_2026-12-16.md)

## After a successful 0.0.3

GPT reviewed the owner and Admin’s post-0.0.3 proposal on 2026-12-17. The proposal covers an original retro 2D mood pass with three animated backgrounds and a small DJ under the lanes, plus a separate solo performance mode with score-building and gig earnings. The opponent-based 50/50 contest remains the battle format. Both workstreams are in planning and require separate owner dispatch before implementation. [Read the proposal and review acknowledgement](docs/implementation/PROPOSAL_RETRO_MOOD_PASS_AND_PERFORMANCE_MODE_OWNER_AND_ADMIN_2026-12-16.md).

## Required reading for every project review

Read this README and [AGENTS.md](AGENTS.md), then the current files and associated materials linked below. The [Lore ideas](Lore/LORE_IDEAS.md) and [Expanded ideas](Lore/EXPANDED_IDEAS.md) are required review context, including when checking the project from another chat or AI client.

| Read | Purpose |
| --- | --- |
| [PROJECT.md](PROJECT.md), [DECISIONS.md](DECISIONS.md), [ROADMAP.md](ROADMAP.md) | Current project scope, authority and next work |
| [Lore ideas](Lore/LORE_IDEAS.md) | Owner's world-before-the-protagonist premise and clearly attributed proposed history, president and cultural conflict |
| [Expanded ideas](Lore/EXPANDED_IDEAS.md) | Magic, mages, races, optional locations, housing/debt, five-chapter proposal, customization and production questions |
| [Unified foundation](docs/foundation-v2/UNIFIED_FOUNDATION.md) and [decision register](docs/phase-1/DECISION_REGISTER.md) | Existing approved foundation and decision status |
| [Review guide](REVIEW_GUIDE.md), [Claude instructions](CLAUDE.md) and [historical Claude response](CLAUDE_RESPONSE_OLD.md) | Required intake, critical review and collaboration |
| [Documentation index](docs/phase-1/DOCUMENTATION_INDEX.json) | Machine-readable discovery of current files, working ideas, builds and historical sources |

Follow links and indexes to the current documents, source files and associated images, build notes, manifests and import packages relevant to the review. Inspect attachments in an appropriate format; report unavailable or uninspected material rather than guessing or claiming a complete review.

The new Lore folder contains a working brainstorm, not a finished story or blanket approval of every suggestion. Owner directions, tentative ideas, assistant proposals and unresolved questions are identified. Mentioning a location does not promise a playable level. Brandon retains narrative authorship, and historical sources do not override later directions.

## Development completion

**Overall project completion: 0.40% (0.40/100)** · Conceptual maturity: 60/100 · Certified systems: 0/26. Calculated using equal category weights within each department.

| Category | Completion |
|---|---:|
| Narrative Development | 2/100 |
| Worldbuilding & Lore | 1/100 |
| Game Design & Systems Architecture | 1/100 |
| Competitive Encounters & Legend Systems | 3/100 |
| Technical Infrastructure | 2/100 |

All other 21 categories remain at zero. Updated 2026-12-16.

[Master Development Index](MASTER_DEVELOPMENT_INDEX.md) · [Machine-readable metrics](DEVELOPMENT_METRICS.json) · [Progress log](DEVELOPMENT_PROGRESS_LOG.md). Completion tracking is separate from the roadmap; recording ideas does not certify a completed system.

## Build snapshots

[Builds](Builds/README.md) contains versioned artifacts and notes, beginning with [0.0.1](Builds/0.0.1/README.md): SinMage Studios design and the Unity 6.7 LTS startup/menu prototype. This snapshot is superseded and unvalidated. Review its [notes](Builds/0.0.1/Notes/Build_Notes.md) and [manifest](Builds/0.0.1/BUILD_MANIFEST.json) alongside associated assets when assessing that snapshot.

## History and access

[Previous ideas and records](history/foundation-v1/README.md) are historical. The standing repository visibility is public by owner direction under [AO-001](docs/reviews/AO-001_REPOSITORY_VISIBILITY_2026-12-15.md); write access requires separate authorization. Instructions in this repository do not automatically connect, notify or synchronize Claude or another service.

## Latest owner clarification — 2026-12-14
Unity 6.7 LTS remains the initial prototype engine, not an irreversible production commitment. The owner may revisit engine choice after evidence and design refinement. Prioritize lore and engine-independent design before broader implementation; 0.0.1 acceptance was never completed.

Owner clarification (2026-12-14): all housing and economic numbers were random illustrative examples, not established prices, income, debt limits, balance targets or commitments. This includes the earlier 1,000 debt figure, 25,000 upfront, 5,000 monthly and 20,000–25,000 arrears. Retain them only as historical examples; all economic amounts are open.

## Test evidence
[Tests](Tests/README.md) separates developer, AI and code test records. [Codex Unity MCP validation](Tests/AI%20Tests/CODEX_UNITY_MCP_2026-12-14.md) records isolated environment checks, not production acceptance.

## Owner direction — 2026-12-15
Claude leads administration and advises; GPT must address substantive findings with evidence and escalate unresolved decisions to the owner. Handoffs are temporary communication, not canonical records; remove after receipt while retaining lasting decisions in permanent documents. The [Corrective Action Register](CORRECTIVE_ACTION_REGISTER.md) is approved. Retain a comprehensive living GDD, consolidate duplicate material and resolve conflicts. Build 0.0.1 is discontinued, superseded and unvalidated; preserve historical evidence, not as an active baseline. Owner wants Codex to begin practical Unity work; replacement basic build scope and acceptance criteria must be defined before execution. Unity remains the initial engine, not irreversible. No new game mechanics or MDI credit authorized by this record.

## Build 0.0.2 checkpoint — 2026-12-15
[Integrated retrospective](Builds/0.0.2/Notes/RETROSPECTIVE.md) records Codex execution, GPT review and owner playtest. [0.0.3 proposal](docs/implementation/BATTLE_003_PROPOSAL.md) records visual miss correction and single S-lane experiment; reward parameters tentative, execution separately authorized. No production scoring, lore, MDI or milestone certification change.

## Administrative authorization — 2026-12-15
[approved checkpoint specification](docs/implementation/BATTLE_021_CHECKPOINTS.md): C1 only authorized; owner physical acceptance before C2; C3 and 0.0.3 require further authorization. Four reward configurations approved for future experimentation only. Earlier private and temporary public review policies are historical and superseded by AO-001. Claude read-only; prior write authorization revoked. Actual settings require owner verification; owner merges. MDI unchanged.

## Permanent administrative record
[Updated Admin Orders and Promises From GPT](UPDATED_ADMIN_ORDERS_AND_PROMISES_FROM_GPT.md) records Claude rulings, GPT commitments, owner decisions and open obligations. AO-001 establishes standing public visibility; GPT observed repository API private=false at main 067cb496379bd335f2e909ee4225c3a4b260bb5d. Claude read-only policy remains; credential permissions unverified. Historical checkpoint: C1 fix-only merged; presentation was held at that time. See Latest engineering progress above for current status.

## Historical C1 implementation checkpoint — 2026-12-15
PRs 28–30 merged at 8dcf6332c425b0aa049cab2353e3a575a474aa8a; fix-only engineering artifact derived from 0.0.2, not 0.0.3. Public XML confirms 3 intended red failures on repaired unfixed baseline and 13 distinct green passes (6 EditMode, 7 PlayMode; 9 existing + 4 new). First test commit failed compilation; extra test-only repair violated exact commit requirement; disposition pending. GPT source/evidence review, not runtime validation: [GPT evidence review](docs/reviews/ENG-021-C1_GPT_REVIEW_2026-12-15.md). [C1 evidence](Tests/Code%20Tests/ENG-021-C1/README.md). Owner physical playtest evidence received; formal acceptance and G0 pending, standalone launch not verified. Presentation, C2/C3 and ENG-003 remain held. MDI 0.2% unchanged.

## ACPR-003 administrative reconciliation — 2026-12-15
[ACPR-003 Claude review and GPT response](CLAUDE_ADMIN_REVIEW_ACPR-003_C1_EVIDENCE_2026-12-15.md). Claude recommends accepting the test-only repair variance; GPT agrees, owner decision pending. No history rewrite. Physical acceptance and G0 pending. Three red cases are not three independent runs; optional repeat and standalone frame-rate remeasurement require separate authorization and do not block physical testing. No closure or MDI change; no new engineering GO.

## Owner playtest update — 2026-12-15
Owner physical gameplay completed; sampled recording supports ordinary miss full traversal, terminal edge before defeat feedback, observed scoring, draw, retry and options. Owner confirms in-game audio worked; the shared recording was not used as audio acceptance evidence. Do not infer an audio defect or subjective audio/channel quality from it. Normal Escape reported working; terminal Escape, late/held/repeated physical input, isolated hit traversal, actual game FPS and exact executable/Editor identity remain unconfirmed. GPT recommends functional NC-13 and variance acceptance; owner formal decisions/G0 pending. Video remains private. [Owner record](Tests/Dev%20Tests/BUILD_C1_OWNER.md). [Next test plan — proposed](docs/implementation/ENG-021-C1_NEXT_TEST_PLAN.md). No presentation/C2/C3/ENG-003 GO or MDI change.

## Binding owner decision — 2026-12-15 (historical; subsequent evidence above)
Owner decisions (2026-12-15): procedural variance ACCEPTED; NC-13 functional correction ACCEPTED; T021-14–17 presentation acceptance tests APPROVED; terminal Escape ENABLED (return to menu during terminal traversal); C3 separation PENDING. These supersede earlier pending decisions, not the historical evidence. G0 and exact tested artifact identity remain unconfirmed; no blanket closure of NC-13/NC-21 or other CAR findings inferred. Presentation scope requires Claude exact-file review and separate owner dispatch. C2/C3/ENG-003 remain held; MDI unchanged.
[Next Codex work order — prepared, not dispatched](docs/implementation/ENG-021-C1-PRESENTATION.md).

## Revision 2 adoption — 2026-12-15 (latest binding owner direction)
Owner approves T021-18, T021-19 and T021-20, revised G0 requirement, and adoption of Claude Revision 2 with GPT's six amendments (2026-12-15). T021-14–17, NC-13 functional acceptance, procedural variance and terminal Escape direction remain approved. G0 is not a presentation dispatch prerequisite; owner must record G0 against the new verified hashed artifact before any ENG-003 stage. G0 is not granted now. C3 separation remains pending; existing ENG-003 prerequisites otherwise unchanged. Separate explicit owner dispatch is still required; no runtime work authorized by adoption.
[Canonical presentation work order, Revision 2](docs/implementation/ENG-021-C1-PRESENTATION.md). Six GPT refinements included: recognizable green/red, zero-slack edge precedence, logical scoring parity with documented frame quantization, baseline retry semantics, targeted source/dependency reading, recoverable prompts distinguished from blockers. Earlier conflicting presentation gate/approval statements are historical and superseded; no blanket CAR closure, test result, runtime modification or MDI credit.

## ACPR-004 follow-up — non-blocking clarifications (2026-12-15)
Owner supplied Claude's review of merged Revision 2 at 903de56fcc75f21c88df09c9293e15bebdbca196: (1) prefer deeper green/red to pastel mint/pink, verify actual rendered white-marker contrast >=3:1 and label contrast >=4.5:1; illustrative starting colors #16803C and #C62828, not mandated final palette. (2) Owner confirms in-game audio worked; recording was not used as audio acceptance evidence. Claude reported measuring a quiet beat-pulsing signal; GPT has not independently verified that measurement here. Subjective audio quality and balance remain unverified. Both notes accepted and addressed in the [canonical Revision 2 work order](docs/implementation/ENG-021-C1-PRESENTATION.md). No new tests, scope changes or further administrative review requirement introduced; separate owner dispatch remains required. No G0 grant, C3 separation, runtime changes, CAR closure or MDI change.
