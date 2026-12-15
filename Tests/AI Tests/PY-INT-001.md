# PY-INT-001 — Python integration test (2026-12-15)
Classification: infrastructure test only; not a game build, release or milestone.
Owner PowerShell mock: 8/8 reported passed, Python 3.12.10, uv 0.13.15, venv, JSON roundtrip, 50→55→45, synthetic XML and independent checksum. JSON SHA-256 161c4d9b45a9045f1e315e70f9f0d33cf0e24b089327d6143759b71e7361e834.
Codex report supplied by owner: disposable Type001_MCP_Test, Unity 6000.7.0f1, native MCP connected, Windows x64.
| Test | Implementer-reported result |
|---|---|
| PY-09 | PASS direct Python, imports, exit 0 |
| PY-10 | PASS local venv, exit 0 |
| PY-11 | PASS bidirectional JSON, malformed rejected |
| PY-12 | PASS actual XML, EditMode 4/4, PlayMode 2/2, no skips |
| PY-13 | PASS 212 distribution files, corruption detected |
Reported test executable archive 44.23 MB, launch successful, zero compilation errors/warnings; two initial analyzer warnings, final Console query zero errors/warnings. Demonstration 128 BPM, 90 seconds, 12 drops, ±150 ms, 50→55→45 and colour indicators. Four existing scene hashes and settings unchanged; production, GitHub, global Python and security untouched, per Codex.
Local evidence root: C:\Users\BBurd\Type001_MCP_Test\PY-INT-001\. REPORT.md, PY-INT-001-Evidence.zip (78 entries), PY-INT-001-Windows.zip, manifest.json, SHA256SUMS.txt, evidence/summary.json, evidence/game.png, evidence/standalone.jpg, exchange/. Scene Assets/PY_INT_001/PY_INT_001.unity.
Microsoft Store alias inaccessible to Codex sandbox; project-local CPython and exact-path launcher reportedly worked including offline uv. Optional uv version-link restricted. Exact installation commands and interpreter path not supplied; obtain from local REPORT.md before reproducing. No security changes.
GPT reviewed submitted report only; source, XML, hashes and screenshots not independently inspected. Owner physical launch and visual acceptance passed (2026-12-15); see below. No game release entry, production change, CAR closure or MDI credit. C1 not started by this test.

## Owner acceptance — 2026-12-15
Owner reported successful standalone launch and supplied screenshot (Screenshot 2026-12-15 124519.webp). GPT visually inspected the supplied screenshot: 128 BPM, 90 seconds, 12 drops, ±150 ms; blue-purple 50%, green 55% (+5), red 45% (-10); Unity validation PASS, Python-to-Unity request accepted, Unity-to-Python response verified, malformed JSON rejected. Physical launch and visual acceptance: PASS, owner-reported with screenshot corroboration. Screenshot remains in conversation; not uploaded to repository. Underlying exchange, raw XML, executable hashes and source were not independently verified by GPT. Accepted for controlled development tooling subject to workspace-specific Python access. This is an infrastructure test only, not a game build, release or milestone; no MDI credit or CAR closure.

## Administrative evidence follow-up
Owner screenshot exists in conversation/local evidence only, not repository; original WebP referenced, no claim of PNG/JPG upload. Local REPORT.md, evidence/summary.json and SHA256SUMS.txt requested but not supplied to GPT. File-only exchange without additional server/open port remains to be confirmed from actual evidence. Disposable test counts (4 EditMode, 2 PlayMode) must never be combined with Prototype002 C1 counts (6 EditMode and 3 PlayMode baseline plus new). No game build or MDI credit.
