# Builds



Versioned Type001 development snapshots. Each version has its own images, reusable build pieces, prototype packages and notes. A version folder can contain a prototype or import package without being a standalone executable or approved release.

| Version | Unity target | Contents | Status |
| --- | --- | --- | --- |
| [0.0.1](0.0.1/README.md) | Unity 6.7 LTS (6000.7.x) | SinMage Studios design and startup/menu import package | Superseded; Unity acceptance never completed |
| [0.0.2](0.0.2/README.md) | 6000.7.0f1 | Musical battle, full source, local Windows player | Functional prototype; C1 fix-only/presentation verified by Codex, G0 pending |

For each new version, create `Images`, `BuildStems`, `Prototypes` and `Notes` beneath its version folder. Use the [build notes template](BUILD_NOTES_TEMPLATE.md) and record the exact delivered files, changes, checks, pending issues and owner feedback. Keep source revisions and artifact hashes so later edits can be traced. Do not overwrite an older numbered snapshot with unrelated new work.

The historical editable Unity source remains under [Unity](../Unity/README.md). The per-version import package contains the corresponding source snapshot. Notes can grow throughout testing; record their dates and author.

## Build 0.0.2 checkpoint — 2026-12-15
[Integrated retrospective](../Builds/0.0.2/Notes/RETROSPECTIVE.md) records Codex execution, GPT review and owner playtest. [0.0.3 proposal](../docs/implementation/BATTLE_003_PROPOSAL.md) records visual miss correction and single S-lane experiment; reward parameters tentative, execution separately authorized. No production scoring, lore, MDI or milestone certification change.

## C1 implementation checkpoint — 2026-12-15
PRs 28–30 merged at 8dcf6332c425b0aa049cab2353e3a575a474aa8a; fix-only engineering artifact derived from 0.0.2, not 0.0.3. Public XML confirms 3 intended red failures on repaired unfixed baseline and 13 distinct green passes (6 EditMode, 7 PlayMode; 9 existing + 4 new). First test commit failed compilation; extra test-only repair violated exact commit requirement; disposition pending. GPT source/evidence review, not runtime validation: [GPT evidence review](../docs/reviews/ENG-021-C1_GPT_REVIEW_2026-12-15.md). [C1 evidence](../Tests/Code%20Tests/ENG-021-C1/README.md). Owner physical evidence received; formal acceptance and G0 pending, standalone launch not verified. Presentation, C2/C3 and ENG-003 remain held. MDI 0.2% unchanged.

## Subsequent owner playtest — 2026-12-15
Owner physical gameplay evidence received; sampled review corroborates miss traversal and terminal defeat sequence. Owner confirms in-game audio worked; the recording does not provide listening evidence. Exact tested artifact/standalone identity, subjective audio quality and remaining physical edge cases unverified. Formal acceptance, variance and G0 pending. See [owner record](../Tests/Dev%20Tests/BUILD_C1_OWNER.md) and [proposed next testing phase](../docs/implementation/ENG-021-C1_NEXT_TEST_PLAN.md). No new scope, release or MDI change.

## Current C1 testing checkpoint — 2026-12-16
Presentation engineering evidence accepted by Claude (ACPR-005); 22 distinct automated cases, 40 passing executions. Subsequent VERIFY: T021-21 PASS (both ZIPs and 426/426 files matched, Codex-reported); T021-23 INSUFFICIENT EVIDENCE (simulated keyboard, including owner-authorized retest). Owner reports standalone green/red feedback and W/S, Enter, Escape working; exact played ZIP unconfirmed; full checklist and G0 pending. Two owner-requested refinements (prevent A mashing; hide NEXT DROP countdown only) await review and separately authorized scope. No 0.0.3, C2/C3/ENG-003 dispatch, CAR closure or MDI change.

[Administrative reconciliation](../docs/reviews/ACPR-005_C1_PRESENTATION_RECONCILIATION_2026-12-16.md) · [Standalone verification](../Tests/Code%20Tests/ENG-021-C1-VERIFY/README.md) · [Owner standalone feedback](../Tests/Code%20Tests/ENG-021-C1-VERIFY/Lead-Designer-Playtest-2026-12-16.md). Earlier dated checkpoint entries are historical.
