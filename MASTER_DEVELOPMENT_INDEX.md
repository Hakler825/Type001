# Master Development Index (MDI) — Revision 1.3
Owner approved 2026-12-14. Independent of the [roadmap](ROADMAP.md). Foundation 2.0; pre-production.

| Metric | Baseline |
|---|---:|
| Total Project Completion (weighted) | 0.40/100 |
| Conceptual Foundation Maturity | 60/100 |
| Certified complete systems | 0/26 |

## Creative & Narrative Development — 20% overall weight

| ID | Category | Completion |
|---|---|---:|
| MDI-1-1 | Narrative Development | 2/100 |
| MDI-1-2 | Worldbuilding & Lore | 1/100 |
| MDI-1-3 | Branching Narrative & Outcome Architecture | 0/100 |
| MDI-1-4 | Game Design & Systems Architecture | 1/100 |

## Musical Systems — 30% overall weight

| ID | Category | Completion |
|---|---|---:|
| MDI-2-1 | Music Composition & Production Engine | 0/100 |
| MDI-2-2 | Musical Performance Systems | 0/100 |
| MDI-2-3 | Audience & Venue Intelligence | 0/100 |
| MDI-2-4 | Competitive Encounters & Legend Systems | 3/100 |
| MDI-2-5 | Original Soundtrack & Ambient Audio | 0/100 |
| MDI-2-6 | Music Export & Sharing Systems | 0/100 |

## RPG & Gameplay Systems — 20% overall weight

| ID | Category | Completion |
|---|---|---:|
| MDI-3-1 | Role-Playing & Career Systems | 0/100 |
| MDI-3-2 | Criminal Underworld & Consequence Systems | 0/100 |
| MDI-3-3 | Itemization & Equipment Architecture | 0/100 |
| MDI-3-4 | Economy & Financial Simulation | 0/100 |
| MDI-3-5 | Progression & Unlock Architecture | 0/100 |
| MDI-3-6 | Failure, Recovery & Checkpoint Systems | 0/100 |

## Visual Production — 15% overall weight

| ID | Category | Completion |
|---|---|---:|
| MDI-4-1 | Visual Art & Environmental Design | 0/100 |
| MDI-4-2 | Character Creation & Customization | 0/100 |
| MDI-4-3 | Animation & Visual Effects | 0/100 |
| MDI-4-4 | User Interface & Experience | 0/100 |

## Engineering & Quality — 15% overall weight

| ID | Category | Completion |
|---|---|---:|
| MDI-5-1 | Technical Infrastructure | 2/100 |
| MDI-5-2 | Data Persistence & Integrity | 0/100 |
| MDI-5-3 | Quality Assurance & Validation | 0/100 |
| MDI-5-4 | Performance & Optimization | 0/100 |
| MDI-5-5 | Accessibility & Compatibility | 0/100 |
| MDI-5-6 | Release & Distribution Readiness | 0/100 |

## Scoring standard
| Score | Classification | Evidence required |
|---:|---|---|
| 0 | Uninitiated | No implementation completed |
| 10 | Initiated | Requirements established and implementation started |
| 20 | Preliminary | Initial functional components exist |
| 30 | Prototype | Basic functionality demonstrated |
| 40 | Functional | Core functionality operational |
| 50 | Alpha | Major intended functionality implemented |
| 60 | Integrated | Connected to dependent systems |
| 70 | Feature complete | All intended functionality present |
| 80 | Beta | Substantial testing and refinement completed |
| 90 | Release candidate | Validated, polished and nearly ready |
| 95 | Final acceptance | Minor outstanding issues only |
| 100 | Certified complete | All acceptance criteria met and owner approved |

## Governance
- Production and conceptual maturity are separate; 60 is the owner baseline, not measured implementation.
- Overall = sum of department scores multiplied by approved department weights / 100. Department scores use approved category weights summing to 100 within each department. Categories are equally weighted within each department. Each department score is its category mean. The weighted aggregate is 0.40/100. No double counting of evidence or summary scores.
- Scores may decrease when defects or scope changes arise. Every change records evidence, acceptance criteria, reviewer, date and reason in the log. Only owner certifies 100. For non-code categories, implementation means actual deliverables, not merely plans.
- New categories require approved scope and weights; retain prior snapshots and disclose denominator changes. Intermediate scores require documented criteria; no fabricated tests. No production authorization implied.
- Keep [machine-readable metrics](DEVELOPMENT_METRICS.json) and [progress log](DEVELOPMENT_PROGRESS_LOG.md) synchronized in the same PR. GPT and Claude review independently; owner resolves disagreements.

Owner-approved intermediate scores: MDI-1-1 Narrative Development = 2/100 for preliminary story direction; MDI-1-2 Worldbuilding & Lore = 1/100 for preliminary world premise. Both are below Initiated (10); no finalized canon, plot or system certification. Conceptual maturity stays 60/100. Owner's subsequent manual MDI update establishes Game Design & Systems Architecture 1/100, Competitive Encounters & Legend Systems 2/100 and Technical Infrastructure 1/100. All other 21 categories remain zero. These are below Initiated and not certified. Owner-reported overall completion: 0.2/100 (0.2%); not a calculated weighted aggregate. Category weights remain pending.

## Engineering evidence checkpoint — 2026-12-16

ENG-025 Slice 1 source is merged. The G3 report records 121 passing automated executions across 49 distinct cases, with publication and test-diff review pending. The owner authorized G4. G0 remains held. Current weighted completion is **0.40/100 (0.40%)**. Competitive Encounters is 3/100 and Technical Infrastructure is 2/100. See the [root README test evidence](README.md#eng-025-test-evidence).

## ENG-025 evidence checkpoint — 2026-12-17

[Published G3 evidence](Tests/Code%20Tests/ENG-025/Slice1/G3/README.md), [Order 2 timing report](Tests/Code%20Tests/ENG-025/Slice1/Order2/README.md) and [ACPR-009 Rev 2](docs/reviews/ACPR-009_REV2_ENG-025_G4_ORDER2_FULL_ADMIN_REPORT_AND_ORDER3_DECISION_2026-12-17.md) document the Slice 1 test progression. G4 candidate delivered privately. G4 regression remains held at 60/61 passing executions. The owner selected Path A and signed off on the physical observations recorded in the [progress log](DEVELOPMENT_PROGRESS_LOG.md#eng-025-g4-order-2-and-owner-playtest--2026-12-17). Formal G0 remains held. Weighted completion is **0.40/100 (0.40%)**.
