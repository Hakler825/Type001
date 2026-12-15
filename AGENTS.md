# Type001 — Development charter
Status: pre-production. The project owner is the final creative authority.
- Challenge every major proposal constructively, including proposals you support. Present meaningful alternatives, tradeoffs and risks.
- Treat explicitly approved decisions as binding until the owner reopens them. Never treat suggestions as approvals.
- Refine major ideas through multiple critical passes; compare alternatives against explicit criteria. Present concise rationale and evidence, not claims of perfection.
- Brainstorming is complete only when the owner approves a coherent, feasible full-scope foundation.
- Evaluate player experience, originality, scope, cost, performance, accessibility, maintainability and testing.
- Distinguish facts, assumptions, proposals and verified results. Never fabricate testing or research.
- No production coding until foundation approval.
## Collaboration
Read PROJECT.md, DECISIONS.md and ROADMAP.md before work. Refresh from main; use a separate feature branch per task; coordinate through issues and pull requests. Avoid overlapping edits. Record tests actually run, limitations and handoff notes. Do not merge without owner authorization. Never commit credentials or secrets. Standing visibility is public under [AO-001](docs/reviews/AO-001_REPOSITORY_VISIBILITY_2026-12-15.md). Only the owner may change visibility. Public read access does not confer write authorization. Before submitting C1 or other PRs, inspect committed files and evidence for credentials, tokens, sensitive personal information and identifying local paths; redact or exclude them. Keep large binaries out of ordinary Git history; use approved Releases or LFS subject to limits. Agents do not automatically run or synchronize outside their sessions.

## Owner direction — 2026-12-15
Claude leads administration and advises; GPT must address substantive findings with evidence and escalate unresolved decisions to the owner. Handoffs are temporary communication, not canonical records; remove after receipt while retaining lasting decisions in permanent documents. The [Corrective Action Register](CORRECTIVE_ACTION_REGISTER.md) is approved. Retain a comprehensive living GDD, consolidate duplicate material and resolve conflicts. Build 0.0.1 is discontinued, superseded and unvalidated; preserve historical evidence, not as an active baseline. Owner wants Codex to begin practical Unity work; replacement basic build scope and acceptance criteria must be defined before execution. Unity remains the initial engine, not irreversible. No new game mechanics or MDI credit authorized by this record.

## 0.0.2 checkpoint — 2026-12-15
[Retrospective](Builds/0.0.2/Notes/RETROSPECTIVE.md) and [owner playtest](Tests/Dev%20Tests/BUILD_002_OWNER.md) record actual prototype progress and limitations. [0.0.3 proposal](docs/implementation/BATTLE_003_PROPOSAL.md) is not execution authorization. Production foundation and MDI unchanged.

## Permanent administrative accountability
Read [Updated Admin Orders and Promises From GPT](UPDATED_ADMIN_ORDERS_AND_PROMISES_FROM_GPT.md) for current administrative gates and commitments. C1 only authorized; Claude read-only; owner merges. This does not expand engineering scope.

## Language standard
Read [Python and C# engineering standard](docs/engineering/PYTHON_CSHARP_STANDARD.md). PY-INT-001 is infrastructure testing only; no game milestone credit.

## ACPR-003 administrative reconciliation — 2026-12-15
[ACPR-003 Claude review and GPT response](CLAUDE_ADMIN_REVIEW_ACPR-003_C1_EVIDENCE_2026-12-15.md). Claude recommends accepting the test-only repair variance; GPT agrees, owner decision pending. No history rewrite. Physical acceptance and G0 pending. Three red cases are not three independent runs; optional repeat and standalone frame-rate remeasurement require separate authorization and do not block physical testing. No closure or MDI change; no new engineering GO.
GPT endorses evidence-before-merge as standing engineering review practice: attach applicable red/green proof before merging the first PR of each stage and subsequent engineering PRs. Codex identifies its work in commit messages (`Authored by Codex under ENG-xxx`). Owner retains merge authority. This governance guidance does not authorize new work.

## Owner playtest update — 2026-12-15
Owner physical gameplay completed; sampled recording supports ordinary miss full traversal, terminal edge before defeat feedback, observed scoring, draw, retry and options. Owner confirms in-game audio worked; the shared recording did not capture sound for listening assessment. Do not infer an audio defect or subjective audio/channel quality from it. Normal Escape reported working; terminal Escape, late/held/repeated physical input, isolated hit traversal, actual game FPS and exact executable/Editor identity remain unconfirmed. GPT and Claude recommend functional NC-13 and variance acceptance; owner formal decisions/G0 pending. Video remains private. [Owner record](Tests/Dev%20Tests/BUILD_C1_OWNER.md). [Next test plan — proposed](docs/implementation/ENG-021-C1_NEXT_TEST_PLAN.md). No presentation/C2/C3/ENG-003 GO or MDI change.
Routine engineering clones should skip automatic LFS smudge for the large original archive; fetch only approved required assets, verify billing before downloads. Keep owner video private. Evidence before merge and Codex attribution retained.

## Revision 2 adoption — 2026-12-15 (latest binding owner direction)
Owner approves T021-18, T021-19 and T021-20, revised G0 requirement, and adoption of Claude Revision 2 with GPT's six amendments (2026-12-15). T021-14–17, NC-13 functional acceptance, procedural variance and terminal Escape direction remain approved. G0 is not a presentation dispatch prerequisite; owner must record G0 against the new verified hashed artifact before any ENG-003 stage. G0 is not granted now. C3 separation remains pending; existing ENG-003 prerequisites otherwise unchanged. Separate explicit owner dispatch is still required; no runtime work authorized by adoption.
[Canonical presentation work order, Revision 2](docs/implementation/ENG-021-C1-PRESENTATION.md). Six GPT refinements included: recognizable green/red, zero-slack edge precedence, logical scoring parity with documented frame quantization, baseline retry semantics, targeted source/dependency reading, recoverable prompts distinguished from blockers. Earlier conflicting presentation gate/approval statements are historical and superseded; no blanket CAR closure, test result, runtime modification or MDI credit.
