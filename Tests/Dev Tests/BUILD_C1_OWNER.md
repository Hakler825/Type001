# C1 fix-only owner physical acceptance

**Status: PHYSICAL PLAYTEST PERFORMED — partial evidence received; formal acceptance and G0 pending.** 2026-12-15. Supersedes initial NOT RUN status in history.

Expected artifact: Type001-C1-FixOnly-Windows-x64.zip, Codex-reported SHA256 ef035ccfd13d4b01817db0ae96603b9ad261ee4928d858c1fbf90e6c09cb19da. Tested executable/Editor identity and actual artifact hash not established; screen label 0.0.2 alone is insufficient. Original LFS archive is not interchangeable.

## Evidence and results
Owner supplied local gameplay recording and Claude's sampled review, followed by GPT's reported sampled visual review. Recording is private, not committed. No independent binary execution or hash verification is claimed by this documentation update. Claude reported recording duration 176.8 s, 30 fps and SHA256 50c1abc73e49297b702e1d356d368e3a5915a76214a33d72fc3b9635e38e6f76; recording FPS is not game FPS. Owner explicitly clarified in-game sound worked but recording has no captured sound for listening assessment; this supersedes earlier audio-track interpretations as acceptance evidence.

| Check | Evidence / disposition |
|---|---|
| Ordinary miss | Owner confirms and sampled video corroborates marker passes target and reaches right edge before reset; observed single −10 |
| Terminal miss | Sampled video corroborates zero dominance then final traversal and defeat display |
| Full battle | Draw at 50/50 observed |
| Retry | Fresh 50/50 observed once; not exhaustive stale-state test |
| Valid hit | +5 and early hit reset observed in samples; full hit traversal reserved for presentation |
| Options | Adjustments observed |
| In-game audio | Owner-reported working; recording not suitable for listening assessment |
| Audio quality/levels/balance | NOT VERIFIED |
| Normal Escape | Owner reports works |
| Terminal Escape | NOT CONFIRMED; preference pending |
| Late/held/repeated A | NOT TRIED physically; automated evidence separate |
| Game FPS | NOT MEASURED |
| Standalone launch / artifact identity | NOT ESTABLISHED |
| Timer | 00:00 during terminal traversal observed; NC-15 reserved for C2 |

## Decisions
GPT and Claude recommend NC-13 functional acceptance and recorded test-only repair variance; owner has not explicitly granted either, or G0. No closure or metric change. Keep original video private including final Explorer frames. No new engineering authorization.

[Code evidence](../Code%20Tests/ENG-021-C1/README.md) | [GPT review](../../docs/reviews/ENG-021-C1_GPT_REVIEW_2026-12-15.md) | [Next test proposal](../../docs/implementation/ENG-021-C1_NEXT_TEST_PLAN.md)
