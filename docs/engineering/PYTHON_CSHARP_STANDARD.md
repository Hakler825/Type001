# Python and C# engineering standard
Owner directs use of both languages. C# for Unity runtime, real-time audio, input, scoring and UI; Python for offline music research, analysis, rhythm data, simulations, asset processing, test XML, manifests and evidence. No arbitrary language quotas, embedded Python runtime or new production dependency authorized.
Use versioned file-based JSON contracts, validate malformed input, isolate environments, record exact interpreter path/version and reproducible setup commands. Prefer standard library and offline operation when feasible. Do not commit interpreters, virtual environments, caches or large test archives. Never weaken security to resolve sandbox restrictions.
Before C1, reproduce direct Python execution in the actual engineering workspace, using the exact-path approach from PY-INT-001 if necessary. Record commands, versions and exit codes; if blocked, mark Python steps BLOCKED and continue C# correction, Unity test runner XML and evidence; Python is optional. Do not claim disposable-project success establishes production-workspace access.
See [PY-INT-001](../../Tests/AI%20Tests/PY-INT-001.md) for reported evidence and limitations.

## Administrative amendments
Record interpreter origin, executable SHA-256, path, version and interpreter used per step. Independently verify artifact hashes with non-Python tooling. Unity/C# alone must suffice for C1 acceptance. See [C1 work order](../implementation/ENG-021-C1.md) for presentation and diagnostic restrictions.

## C1 checkpoint — 2026-12-15
Merged fix-only implementation; 13 distinct automated passes in public XML, first-commit compilation variance pending review. Owner physical playtest and G0 pending; standalone launch not verified. No 0.0.3, presentation, C2/C3 or ENG-003 authorization. [C1 review](../../docs/reviews/ENG-021-C1_GPT_REVIEW_2026-12-15.md); [C1 evidence](../../Tests/Code%20Tests/ENG-021-C1/README.md). MDI 0.2% unchanged.
Codex reports successful C1 offline audit and packaging with CPython 3.12.10 from the uv-managed PY-INT-001 environment, interpreter SHA256 f41189ee84825ffeea37fcea2dd7d3004fafa86458ce4f1243a4be59dc611907. Independent PowerShell artifact hash comparison reported. Private interpreter path retained locally; Python remains optional for C# acceptance. No new runtime dependency.
