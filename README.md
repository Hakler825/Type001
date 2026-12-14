# Type001

Status: pre-production · Phase 1 foundation draft v1.0 · 2026-12-14

Type001 is a story-driven music-career RPG in a cyberpunk/steampunk world with fantasy possibilities. Players create actual tracks, perform with effects and transitions, compete for crowds, and manage the personal and financial consequences of an emerging music career.

## Start here

| Read | Purpose |
| --- | --- |
| [AGENTS.md](AGENTS.md) | Existing development charter for contributors and AI clients |
| [PROJECT.md](PROJECT.md) | Current project summary and core constraints |
| [DECISIONS.md](DECISIONS.md) | Entry point to binding decisions and superseded ideas |
| [ROADMAP.md](ROADMAP.md) | Current stage and next work |
| [REVIEW_GUIDE.md](REVIEW_GUIDE.md) | A consistent review process for people and AI tools |
| [Phase 1 document index](docs/phase-1/README.md) | Complete GDD, feasibility, scope, decisions and roadmap |
| [Compact chat handoff](docs/phase-1/CHAT_HANDOFF.md) | Context for another chat or client |

## Current rules that must survive a handoff

- Musical score: **50 raw + 20 live effects + 10 track transitions = 80**. Clothing adds up to 10; gear adds up to 9; **player maximum is 99**.
- Event targets: paid gig 50, regular battle 60, legend 85, late professional performance 90; **only 99 wins the ordinary final boss**.
- Failure restores the **exact campaign checkpoint after the last legend**, including choices and campaign songs. Later choices can change on replay.
- A separate mixer collects musical material across careers. **Sharing is the last priority.**
- Musical content is randomized; progression-critical tools and gear are not.
- No production coding has begun. No engine or complete numeric balance has been approved.

The [full decision register](docs/phase-1/DECISION_REGISTER.md) distinguishes binding requirements, targets, proposals and open questions. Earlier interview notes contain superseded proposals and are labelled as history.

## Reading from other clients

The active documents are plain UTF-8 Markdown; the [machine-readable index](docs/phase-1/DOCUMENTATION_INDEX.json) identifies current sources and historical exports. Navigation uses repository-relative links. No ChatGPT session, Library URL or local workspace path is required to read the active specification.

This repository remains private. A person or client needs its own authorized repository access; uploading documentation does not connect Claude or another service automatically. The original [CLAUDE.md](CLAUDE.md) points to the shared development charter and root entry points.

Original standalone deliverables are preserved under [exports](docs/phase-1/exports/README.md). Use the current source documents for reviews and edits, and use the original exports as versioned snapshots.
