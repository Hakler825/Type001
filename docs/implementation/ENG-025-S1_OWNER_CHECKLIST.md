# ENG-025-S1 — Owner physical acceptance checklist (template)

**Date:** 2026-12-16 · **Status:** draft for Claude exact-file review; no checklist entry is a pass.  
Companion to [ENG-025-S1 review candidate](ENG-025-S1_CODEX_ASSIGNMENT.md). For owner hardware play only, after authorized engineering delivers the exact new candidate. Not a Codex engineering test or G0 grant.

## 1. Identify the exact candidate before playing

Expected candidate name (proposed): `Type001-0.0.25-S1-Candidate-Windows-x64.zip`. Verify Codex report has its exact archive name, byte size, source commit, ZIP SHA-256, gameplay DLL SHA-256 and manifest. Copy exact ZIP to local folder, from its containing folder use:

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath ".\Type001-0.0.25-S1-Candidate-Windows-x64.zip"
```

If actual approved name differs, select exact file; do not substitute old presentation ZIP, launcher or partial folder. Record returned hash and compare to Codex-derived value. If mismatch or missing archive, HOLD acceptance and explain. Extract matching complete ZIP to fresh location, launch the EXE from that extraction; no private paths in shared evidence. Screen may still show 0.0.2 in S1, identity determined by ZIP not version label or identical launcher. Optional DLL hash from matching extracted distribution, not replacement for archive identity. Q6 prior presentation hash is a separate historical task; don't reuse it as new candidate identity.

| Record | Owner value |
|---|---|
| Date / OS / display refresh / audio device | |
| Candidate exact filename / size | |
| Build source SHA / reported expected ZIP SHA-256 | |
| Owner-derived ZIP SHA-256 / match yes or no | |
| Optional gameplay DLL SHA-256 | |
| Physical keyboard / focus / notes | |

## 2. Physical checklist

Record PASS / FAIL / NOT RUN / INSUFFICIENT EVIDENCE and brief actual observation for each. Do not mark passed solely from a Codex test. Multiple fresh battles are expected. Stop if a mismatch or defect affects acceptance; preserve private captures if useful, do not post raw personally identifying recordings.

| ID | Owner action | Expected result | Result / notes |
|---|---|---|---|
| P01 | Launch matched full extraction; menu via W/S, Enter, Options and audio test; return | Navigation works, audio audible, sliders retained, clean menu. | |
| P02 | Fresh Testing Battle | 50/50, clean timeline/audio, one A meter, no old cue/feedback. | |
| P03 | First A precisely at center target | Green/HIT +5 once, marker continues to edge. Try extra A after hit: no further score/flash. | |
| P04 | Press A clearly outside center during active approach, then press again within target | Immediate red/MISS −10 once, no rescue/extra penalty, marker continues to edge, PRESS A absent for committed miss. | |
| P05 | Press between active drops, hold A through next approach/target; release and fresh press | Between-zone input ignored, old held key cannot hit or add penalty; no input by expiry produces single ordinary miss; next fresh eligible input can hit. | |
| P06 | Skip a full drop; try late/repeated A after expiry | Exactly one red/MISS −10, no extra score/pulse; full traversal. | |
| P07 | Reach 10 points, early miss on next active drop | Immediate 0, terminal lock, resolved marker travels fully to edge before defeat feedback; A/Enter/click ineffective during travel. Retry after result. | |
| P08 | Repeat terminal early miss, Escape during traversal (early, near edge and on edge in separate runs if practical); normal Escape from playing/result | One clean menu return, no duplicate fade/load/stale marker; Escape remains effective. | |
| P09 | Retry/re-enter while A physically held, then release and make fresh press | Fresh 50/50, new timeline, no accidental hit/penalty from old held key or stale cues; fresh press works. | |
| P10 | Reach drops 11/12 (82.5 s target, 84.375 s shared edge/next approach, 86.25 s target); separate hit and miss cases (including early 11 miss and fresh A at seam if practical) | No skipped/duplicated marker or opportunity; new approach takes seam, one attempt only; final traversal before 90 s. | |
| P11 | Observe HUD before, during and after valid window; play hit/miss and final bars | No NEXT DROP; PRESS A shown only eligible unresolved window and hidden after commitment; FINAL BARS retained correctly; overall clock, target, marker, score and HIT/MISS remain legible. | |
| P12 | Assess visual polish, spacing, contrast and comfortable feedback | Tighter UI, obvious score/target hierarchy, no text overlaps/clipping or large empty countdown gap; no uncomfortable repeated/high-contrast full-screen flashes; green/red also distinguishable by text. | |
| P13 | Reach results and retry; check Options, audio channel behavior subjectively, Escape, normal exit | Original controls/outcomes and audio work; no stale states or unintended changes. | |

## 3. Owner decision — separate from test results

- Candidate ZIP match: YES / NO / NOT RUN
- All mandatory checklist items acceptable or explicitly resolved under approved procedure: YES / HOLD
- NC-13 separate owner disposition: OPEN / OTHER EXPLICIT DECISION (no closure inferred)
- NC-21 separate owner disposition: OPEN / OTHER EXPLICIT DECISION
- Owner G0: GRANT / HOLD (only after applicable prerequisites)
- Exact accepted candidate SHA-256:
- Date and owner decision notes:

No G0 by PR merge, a matching EXE, Codex launch, model, simulated input, or a partial checklist. S1 G0 **must precede any S-lane work**; separate C2/C3/ENG-003 prerequisites and S2 dispatch remain applicable. This template authorizes no new phase, CAR closure or MDI credit.
