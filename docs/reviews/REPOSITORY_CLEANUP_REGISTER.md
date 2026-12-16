# Repository Cleanup Register
Append-only receipt of actual deletions and relocations from the active tree. Do not use this as a backup or duplicate-content archive. Append future cleanup entries with date, authority, original path, action, verification, retained location if applicable, and PR/commit. Corrections append rather than erase prior receipts. Git history is not rewritten.

## 2026-12-15 — AO-002
Owner authorized GPT to execute; owner merges. Base 21e3264f6fd653a16bbcaec886fc0c6ac8b3cf5b. Changes proposed on docs/ao-002-repository-cleanup; not yet merged. Tier A commit bb6749baf197026285d6f75d9bd03b9448ee3860; Tier B commit d5b802b631d39f0c8f55348821c469395a523f1d.

### Deletion receipt
| Original path | Removed bytes | Verified identical retained blob/location |
|---|---:|---|
| Releases/Type001_FrontEnd_v0.1.unitypackage | 1,209,891 | a9450a84795f36a08df8b72995cb37fd044d875b — Builds/0.0.1/Prototypes/Type001_0.0.1_Unity6.7LTS.unitypackage |
| docs/phase-1/exports/Type001_Chat_Handoff.txt | 4,813 | 97488e7b712858e1376825ff941614fc0fd1d014 — history/foundation-v1/docs/phase-1/CHAT_HANDOFF.md |

Two duplicate paths removed; 1,214,704 logical bytes from current tree, not reclaimed storage. No backup copies created for these deletions.

### Relocation receipt (not deletions of unique content)
| Original | Destination | Evidence |
|---|---|---|
| docs/phase-1/exports/Type001_Phase1_Repository_Package_v1.zip | history/foundation-v1/Type001_Phase1_Repository_Package_v1.zip | Same blob 942a1e45fee381d0d2c920f586d2c71650924ec2 |
| docs/phase-1/exports/Type001_Phase1_Foundation_v1.md | history/foundation-v1/Type001_Phase1_Foundation_v1.md | Same blob 616bc42b79a4c89b249d95d378e9166ee4ade97b |
| docs/phase-1/history/Type001_Phase1_Working_Record.md | history/foundation-v1/Type001_Phase1_Working_Record.md | Original 3b6dc18483e4f676efbfa89685c71c60fce2432d; relative links only repaired |

### Verification and exceptions
A1 verified identical blob and size. A2 verified historical record but live Lore citation is protected; keep original. A3 ZIP fetched base64, decoded, decompressed nine entries, computed Git blob SHA-1 per entry; ZIP hash matched tree. Four documents matched retained historical blobs (handoff, concept, scope, feasibility); decision register, roadmap, GDD, README and SHA256SUMS lacked exact matches. Preserve ZIP by move. A4 text handoff differs from active v2 handoff but is byte-identical to archived v1 handoff; delete duplicate only. A5 all eleven archived twins differ from active blobs; retain. B1 ACPR-003 stays in root because protected C1 implementation and review files cite it; B2 permanent admin record stays in root because moving requires changing those references and relative links to protected records; conservative deferral, not a claim of redundancy. B3/B4 completed. No Tier C execution.

### Reference check
GitHub repository code search for eight candidate filenames returned indexed results at a6bcc76 (older than base); direct reads at base checked returned link-bearing documents and selected protected docs. Attempted complete text scan exceeded connector tool-call limit. Known active references repaired; full repository-wide zero-broken-link certification NOT VERIFIED. Archived v1 DOCUMENTATION_INDEX.json remains an immutable historical publication checksum list, not a live navigation index; original paths intentionally retained there. See Git base for historical original links. No runtime/test/build 0.0.2/Lore/engineering/C1 spec/CAR/MDI edits.

## 2026-12-15 — AO-002-R1 correction and merge confirmation
Administrative correction authorized by owner; append-only. A4's original receipt contains a transcription typo: `97488e7b712858e1376825ff941614fc0fd1d014` should read `97488e7b712858e1376825ff941914fc0fd1d014`. GPT verified the correct blob in both the pre-cleanup tree and the retained archived v1 handoff on main. The file, size (4,813 bytes), deletion and retained location in the original row remain correct.

PR #38 was merged by the owner on 2026-12-15 at 18:53:51 EST (23:53:51 UTC), merge commit `4308e3202c269676a107b2e8f02e17544ad8016f`. Verified via GitHub PR metadata. This confirmation supersedes the original entry's “not yet merged” wording without altering the historical entry. No scope, CAR, MDI, gate or dispatch change.
