# C1 fix-only owner physical acceptance

**Status: PHYSICAL PLAYTEST PERFORMED — partial evidence received; functional correction accepted; G0 pending.** 2026-12-15. Supersedes initial NOT RUN status in history.

Expected artifact: Type001-C1-FixOnly-Windows-x64.zip, Codex-reported SHA256 ef035ccfd13d4b01817db0ae96603b9ad261ee4928d858c1fbf90e6c09cb19da. Tested executable/Editor identity and actual artifact hash not established; screen label 0.0.2 alone is insufficient. Original LFS archive is not interchangeable.

## Evidence and results
Owner supplied local gameplay recording and Claude's sampled review, followed by GPT's reported sampled visual review. Recording is private, not committed. No independent binary execution or hash verification is claimed by this documentation update. Claude reported recording duration 176.8 s, 30 fps and SHA256 50c1abc73e49297b702e1d356d368e3a5915a76214a33d72fc3b9635e38e6f76; recording FPS is not game FPS. Owner explicitly clarified in-game sound worked but the recording was not used as audio acceptance evidence; this supersedes earlier audio-track interpretations as acceptance evidence.

| Check | Evidence / disposition |
|---|---|
| Ordinary miss | Owner confirms and sampled video corroborates marker passes target and reaches right edge before reset; observed single −10 |
| Terminal miss | Sampled video corroborates zero dominance then final traversal and defeat display |
| Full battle | Draw at 50/50 observed |
| Retry | Fresh 50/50 observed once; not exhaustive stale-state test |
| Valid hit | +5 and early hit reset observed in samples; full hit traversal reserved for presentation |
| Options | Adjustments observed |
| In-game audio | Owner-reported working; recording not used as audio acceptance evidence |
| Audio quality/levels/balance | NOT VERIFIED |
| Normal Escape | Owner reports works |
| Terminal Escape | NOT CONFIRMED in previous playtest; owner now requires enabled during terminal traversal |
| Late/held/repeated A | NOT TRIED physically; automated evidence separate |
| Game FPS | NOT MEASURED |
| Standalone launch / artifact identity | NOT ESTABLISHED |
| Timer | 00:00 during terminal traversal observed; NC-15 reserved for C2 |

## Decisions
Owner accepts NC-13 functional correction and recorded test-only repair variance. G0 and artifact identity still pending; no blanket CAR closure or metric change. Keep original video private including final Explorer frames. No new engineering authorization.

[Code evidence](../Code%20Tests/ENG-021-C1/README.md) | [GPT review](../../docs/reviews/ENG-021-C1_GPT_REVIEW_2026-12-15.md) | [Next test proposal](../../docs/implementation/ENG-021-C1_NEXT_TEST_PLAN.md)

## Binding owner decision — 2026-12-15 (latest)
Owner decisions (2026-12-15): procedural variance ACCEPTED; NC-13 functional correction ACCEPTED; T021-14–17 presentation acceptance tests APPROVED; terminal Escape ENABLED (return to menu during terminal traversal); C3 separation PENDING. These supersede earlier pending decisions, not the historical evidence. G0 and exact tested artifact identity remain unconfirmed; no blanket closure of NC-13/NC-21 or other CAR findings inferred. Presentation scope requires Claude exact-file review and separate owner dispatch. C2/C3/ENG-003 remain held; MDI unchanged.
[Next Codex work order — prepared, not dispatched](../../docs/implementation/ENG-021-C1-PRESENTATION.md).

## Revision 2 adoption — 2026-12-15 (latest binding owner direction)
Owner approves T021-18, T021-19 and T021-20, revised G0 requirement, and adoption of Claude Revision 2 with GPT's six amendments (2026-12-15). T021-14–17, NC-13 functional acceptance, procedural variance and terminal Escape direction remain approved. G0 is not a presentation dispatch prerequisite; owner must record G0 against the new verified hashed artifact before any ENG-003 stage. G0 is not granted now. C3 separation remains pending; existing ENG-003 prerequisites otherwise unchanged. Separate explicit owner dispatch is still required; no runtime work authorized by adoption.
[Canonical presentation work order, Revision 2](../../docs/implementation/ENG-021-C1-PRESENTATION.md). Six GPT refinements included: recognizable green/red, zero-slack edge precedence, logical scoring parity with documented frame quantization, baseline retry semantics, targeted source/dependency reading, recoverable prompts distinguished from blockers. Earlier conflicting presentation gate/approval statements are historical and superseded; no blanket CAR closure, test result, runtime modification or MDI credit.

## ACPR-004 follow-up — non-blocking clarifications (2026-12-15)
Owner supplied Claude's review of merged Revision 2 at 903de56fcc75f21c88df09c9293e15bebdbca196: (1) prefer deeper green/red to pastel mint/pink, verify actual rendered white-marker contrast >=3:1 and label contrast >=4.5:1; illustrative starting colors #16803C and #C62828, not mandated final palette. (2) Owner confirms in-game audio worked; recording was not used as audio acceptance evidence. Claude reported measuring a quiet beat-pulsing signal; GPT has not independently verified that measurement here. Subjective audio quality and balance remain unverified. Both notes accepted and addressed in the [canonical Revision 2 work order](../../docs/implementation/ENG-021-C1-PRESENTATION.md). No new tests, scope changes or further administrative review requirement introduced; separate owner dispatch remains required. No G0 grant, C3 separation, runtime changes, CAR closure or MDI change.
