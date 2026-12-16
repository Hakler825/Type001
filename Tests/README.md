# Tests
Separate evidence from production completion. Each record should identify scope, executor, date, environment, expected and observed results, evidence, limitations and pending checks.
- [Dev Tests](Dev%20Tests/README.md): developer workflow and manual acceptance.
- [AI Tests](AI%20Tests/README.md): AI integration and agent capability validation.
- [Code Tests](Code%20Tests/README.md): unit, integration and regression evidence.

## 0.0.2 checkpoint — 2026-12-15
[Retrospective](../Builds/0.0.2/Notes/RETROSPECTIVE.md) and [owner playtest](../Tests/Dev%20Tests/BUILD_002_OWNER.md) record actual prototype progress and limitations. [0.0.3 proposal](../docs/implementation/BATTLE_003_PROPOSAL.md) is not execution authorization. Production foundation and MDI unchanged.

## C1 checkpoint — 2026-12-15
Merged fix-only implementation; 13 distinct automated passes in public XML, first-commit compilation variance pending review. Owner physical evidence received; formal acceptance and G0 pending; standalone launch not verified. No 0.0.3, presentation, C2/C3 or ENG-003 authorization. [C1 review](../docs/reviews/ENG-021-C1_GPT_REVIEW_2026-12-15.md); [C1 evidence](../Tests/Code%20Tests/ENG-021-C1/README.md). MDI 0.2% unchanged.

## Subsequent owner playtest — 2026-12-15
Owner physical gameplay evidence received; sampled review corroborates miss traversal and terminal defeat sequence. Owner confirms in-game audio worked; the recording does not provide listening evidence. Exact tested artifact/standalone identity, subjective audio quality and remaining physical edge cases unverified. Formal acceptance, variance and G0 pending. See [owner record](../Tests/Dev%20Tests/BUILD_C1_OWNER.md) and [proposed next testing phase](../docs/implementation/ENG-021-C1_NEXT_TEST_PLAN.md). No new scope, release or MDI change.

## C1 presentation delivery — 2026-12-16
PRs #41/#42 merged; Claude accepted engineering evidence only. GPT read all six XML exports: baseline 2 pass/7 fail; 9/9 in each of three same-session final runs; 6/6 EditMode and 7/7 legacy PlayMode. 22 distinct final cases, 40 passing executions. Recorded logical parity 93/93; sampled flash duration is game-state evidence. Standalone hardware keyboard and owner physical acceptance pending. [Evidence](Code%20Tests/ENG-021-C1-PRESENTATION/README.md) · [Unchecked owner checklist](Code%20Tests/ENG-021-C1-PRESENTATION/Owner-checklist.md) · [ACPR-005 reconciliation](../docs/reviews/ACPR-005_C1_PRESENTATION_RECONCILIATION_2026-12-16.md). G0 requires verified ZIP SHA-256, never EXE alone. No new dispatch or metric change.

## Current C1 testing checkpoint — 2026-12-16
Presentation engineering evidence accepted by Claude (ACPR-005); 22 distinct automated cases, 40 passing executions. Subsequent VERIFY: T021-21 PASS (both ZIPs and 426/426 files matched, Codex-reported); T021-23 INSUFFICIENT EVIDENCE (simulated keyboard, including owner-authorized retest). Owner reports standalone green/red feedback and W/S, Enter, Escape working; exact played ZIP unconfirmed; full checklist and G0 pending. Two owner-requested refinements (prevent A mashing; hide NEXT DROP countdown only) await review and separately authorized scope. No 0.0.3, C2/C3/ENG-003 dispatch, CAR closure or MDI change.

[Administrative reconciliation](../docs/reviews/ACPR-005_C1_PRESENTATION_RECONCILIATION_2026-12-16.md) · [Standalone verification](../Tests/Code%20Tests/ENG-021-C1-VERIFY/README.md) · [Owner standalone feedback](../Tests/Code%20Tests/ENG-021-C1-VERIFY/Lead-Designer-Playtest-2026-12-16.md). Earlier dated checkpoint entries are historical.
