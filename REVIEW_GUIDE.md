# Type001 — Review Guide for People and AI Clients

This guide makes the foundation reviewable without the originating conversation. It supplements the existing [AGENTS.md](AGENTS.md) and [CLAUDE.md](CLAUDE.md); it does not replace their collaboration rules.

## Read order

1. [PROJECT.md](PROJECT.md), [DECISIONS.md](DECISIONS.md), [ROADMAP.md](ROADMAP.md).
2. [Full decision register](docs/phase-1/DECISION_REGISTER.md).
3. [GDD](docs/phase-1/GAME_DESIGN_DOCUMENT.md), [feasibility report](docs/phase-1/TECHNICAL_FEASIBILITY.md), [scope](docs/phase-1/PROJECT_SCOPE.md) and [full roadmap](docs/phase-1/DEVELOPMENT_ROADMAP.md).
4. [Chat handoff](docs/phase-1/CHAT_HANDOFF.md) for a compact restatement.
5. Historical files only when checking how a decision evolved.

The [documentation index](docs/phase-1/DOCUMENTATION_INDEX.json) provides paths, roles and checksums for clients that prefer structured discovery. All active specifications are UTF-8 text. Reading requires no proprietary viewer or external ChatGPT file reference.

## Review the current foundation

- Preserve the approved 50/20/10 musical split and the 99 player ceiling.
- Distinguish exact campaign rollback from persistent standalone mixer collection data. Do not reintroduce locked post-checkpoint choices or saved failed-chapter campaign songs.
- Test assumptions around two-song creation time, four-week months, living costs and eligibility.
- Challenge whether scoring has audible meaning, resists exploits and permits several valid perfect performances.
- Evaluate actual audio timing, project-version restoration, garment fitting and content production; a plausible description is not evidence of implementation.
- Treat character counts, style count and campaign duration as targets with explicit production questions.
- Respect Brandon's narrative authorship. Identify missing motives/continuity/production detail without inventing an approved cast or plot.
- Keep sharing last and keep online services outside the core commitment.

## Suggested finding format

| Field | What to record |
| --- | --- |
| Location | Exact file and section, plus decision ID when relevant |
| Finding | Concrete contradiction, defect, missing requirement or unsupported assumption |
| Consequence | Effect on player experience, feasibility, scope, reliability or reviewability |
| Evidence | Source, measured result or explicit reasoning; identify untested inference |
| Candidate fix | Smallest coherent change and its tradeoff |
| Authority | Whether the fix respects binding decisions or needs the owner to reopen one |

Do not report hypothetical tests as completed. Say whether review was documentation-only, code inspection, an executed test or a hands-on playthrough. Another model agreeing is not a substitute for measurement or player feedback.

## Review lanes

| Lane | Main questions |
| --- | --- |
| Creative/story | Are tone, world, character motives and consequences coherent without copying reference works? |
| Music/gameplay | Do raw material, live effects and transitions create meaningful decisions and fair feedback? |
| Architecture | Can audio, campaign state, profile data and presentation be isolated and reproduced? |
| Production | Do measured asset/content workflows support the proposed quantity? |
| QA | Are boundaries, failure states, routes, seeds and save corruption covered by a real plan? |
| Market | Is the intended audience and distinctive combination supported by research rather than assumed? |

## Access and collaboration

Repository access is private and separately authorized per person or client. This publication does not authorize installing integrations, adding collaborators, exposing credentials or changing visibility. Read/write access and automatic review capabilities must be verified for the client actually used.

Use the branch/PR workflow in AGENTS.md. Keep findings and changes reviewable in the repository. If merely reviewing, return findings; do not alter approved decisions or begin production code without the owner's instruction.

## Latest review
Read [independent review and owner clarification](docs/phase-1/INDEPENDENT_REVIEW.md) alongside D-022. Claude introduction is pending; no external integration action is authorized.
