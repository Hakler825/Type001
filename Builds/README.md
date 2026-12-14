# Builds

Versioned Type001 development snapshots. Each version has its own images, reusable build pieces, prototype packages and notes. A version folder can contain a prototype or import package without being a standalone executable or approved release.

| Version | Unity target | Contents | Status |
| --- | --- | --- | --- |
| [0.0.1](0.0.1/README.md) | Unity 6.7 LTS (6000.7.x) | SinMage Studios design and startup/menu import package | Prototype; Unity acceptance pending |

For each new version, create `Images`, `BuildStems`, `Prototypes` and `Notes` beneath its version folder. Use the [build notes template](BUILD_NOTES_TEMPLATE.md) and record the exact delivered files, changes, checks, pending issues and owner feedback. Keep source revisions and artifact hashes so later edits can be traced. Do not overwrite an older numbered snapshot with unrelated new work.

The active editable Unity source remains under [Unity](../Unity/README.md). The per-version import package contains the corresponding source snapshot. Notes can grow throughout testing; record their dates and author.
