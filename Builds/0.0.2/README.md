# TYPE001 • 0.0.2 musical battle

Owner-authorized engineering prototype for Windows x64. Separate from the retired 0.0.1 archive. No MDI change or production scoring decision.

## Review and Windows distribution

Codex ran the prototype locally in Unity and launched the Windows player. GPT and Claude can review the source, [engineering report](Notes/Engineering.md), [test results](../../Tests/Code%20Tests/0.0.2) and [manifest](BUILD_MANIFEST.json) without running the game. Clean-checkout validation and human listening remain pending.

The prepared WAVs, screenshots and Windows build remain local. The owner can manually upload `Type001-0.0.2-Windows-x64.zip` when ready. Share the complete ZIP so the player has its data, music and runtime libraries. Extract it before launching `Type001.exe`. The offline audio preparation below applies only to source checkouts.

## Reproduce from this branch

1. Use Windows x64 with Unity **6000.7.0f1 (ea2b73bb28cf)** and Windows standalone Mono support. Close the checkout in Unity before preparing the WAV files. Do not import the retired package.
2. From the repository root run these commands in Windows PowerShell. The offline C# renderer uses the installed .NET Framework compiler. It checks SHA-256 and refuses to replace differing files.

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ "/out:$env:TEMP\Type001Render002.exe" Builds\0.0.2\BuildStems\Render002.cs
& "$env:TEMP\Type001Render002.exe" Unity\Prototype002\Assets\Type001\Resources
```

3. Require the message `Verified all WAV files.` before opening **Unity/Prototype002** from Hub. WAVs are local prepared assets. Their importer metadata is versioned. The renderer is outside Assets and never runs in the game. LFS quota was unavailable, so don't stage the rendered WAVs for upload until reviewed.
4. Let Package Manager resolve Packages/manifest.json and packages-lock.json. This Universal 2D project uses URP 17.7.0, Input System 6.7.0 and Test Framework 1.9.0. The checkout omits the host Editor's MCP integration, cloud identity and unused scene template. The authorized open project retained its integration.
5. Open Assets/Type001/MainMenu.unity and press Play. Use Type001 → Build Windows for Build/Windows/Type001.exe. Keep the entire player directory together, excluding the diagnostic backup directory.
6. In Window → General → Test Runner run Type001.Edit and Type001.Play. Start at comfortable speaker volume. Keep Game view focused, allow over 100 seconds, and avoid other input. Tests use simulated keyboard events, and the walkthrough writes images in TestResults. Run with fresh default settings for channel measurements.

## Play

Use mouse or W/S and Enter. Change options with A/D or drag. Escape backs out. Start with low physical speaker volume, then run the left, right, stereo probe. Each side lasts 1.5 seconds. Options persist using namespaced PlayerPrefs.

Choose Testing Battle. Press and release A as the playhead enters the blue band. Each hit gives 5 points and each miss costs 10. You start at 50. Zero ends the round immediately. After 90 seconds the higher percentage wins. A tie offers a retry. Escape leaves the battle.

## Source map

Under Assets/Type001, Runtime/Battle.cs holds the editable Rules and deterministic model. The TestingBattle scene serializes those defaults on Type001 → Stage. Stage.cs handles input and navigation, Panel.cs draws the interface, Options.cs clamps and stores preferences, Sound/Deck.cs schedules preloaded PCM clips on one DSP clock, and Sound/Channel.cs smooths EQ, balance and gain per sample. A bounded transfer before complementary track gains limits combined output. Editor/PrototypeBuild.cs contains scene preparation and Windows build commands. Tests/Edit and Tests/Play contain the automated suites.

See [engineering evidence](Notes/Engineering.md) and [manifest](BUILD_MANIFEST.json). Human listening, device latency, subjective loudness matching, enjoyment and final acceptance remain open.
## 0.0.2 checkpoint — 2026-12-15
[Retrospective](../../Builds/0.0.2/Notes/RETROSPECTIVE.md) and [owner playtest](../../Tests/Dev%20Tests/BUILD_002_OWNER.md) record actual prototype progress and limitations. [0.0.3 proposal](../../docs/implementation/BATTLE_003_PROPOSAL.md) is not execution authorization. Production foundation and MDI unchanged.

## C1 implementation checkpoint — 2026-12-15
PRs 28–30 merged at 8dcf6332c425b0aa049cab2353e3a575a474aa8a; fix-only engineering artifact derived from 0.0.2, not 0.0.3. Public XML confirms 3 intended red failures on repaired unfixed baseline and 13 distinct green passes (6 EditMode, 7 PlayMode; 9 existing + 4 new). First test commit failed compilation; extra test-only repair violated exact commit requirement; disposition pending. GPT source/evidence review, not runtime validation: [GPT evidence review](../../docs/reviews/ENG-021-C1_GPT_REVIEW_2026-12-15.md). [C1 evidence](../../Tests/Code%20Tests/ENG-021-C1/README.md). Owner physical evidence received; formal acceptance and G0 pending, standalone launch not verified. Presentation, C2/C3 and ENG-003 remain held. MDI 0.2% unchanged.
Original owner-added `Build 0.0.2.zip` is an LFS pointer declaring 953,896,026 bytes, SHA256 f329313f96994fe9479062154b2e991fb4a623e68463044e7198cb1aa85ccf03; not the previously reported local ZIP hash. Payload not inspected. Original manifest retained. C1 fix-only ZIP is separate, local per Codex, 73,653,683 bytes, 213 files, SHA256 ef035ccfd13d4b01817db0ae96603b9ad261ee4928d858c1fbf90e6c09cb19da.

## Subsequent owner playtest — 2026-12-15
Owner physical gameplay evidence received; sampled review corroborates miss traversal and terminal defeat sequence. Owner confirms in-game audio worked; the recording does not provide listening evidence. Exact tested artifact/standalone identity, subjective audio quality and remaining physical edge cases unverified. Formal acceptance, variance and G0 pending. See [owner record](../../Tests/Dev%20Tests/BUILD_C1_OWNER.md) and [proposed next testing phase](../../docs/implementation/ENG-021-C1_NEXT_TEST_PLAN.md). No new scope, release or MDI change.

## Current C1 testing checkpoint — 2026-12-16
Presentation engineering evidence accepted by Claude (ACPR-005); 22 distinct automated cases, 40 passing executions. Subsequent VERIFY: T021-21 PASS (both ZIPs and 426/426 files matched, Codex-reported); T021-23 INSUFFICIENT EVIDENCE (simulated keyboard, including owner-authorized retest). Owner reports standalone green/red feedback and W/S, Enter, Escape working; exact played ZIP unconfirmed; full checklist and G0 pending. Two owner-requested refinements (prevent A mashing; hide NEXT DROP countdown only) await review and separately authorized scope. No 0.0.3, C2/C3/ENG-003 dispatch, CAR closure or MDI change.

[Administrative reconciliation](../../docs/reviews/ACPR-005_C1_PRESENTATION_RECONCILIATION_2026-12-16.md) · [Standalone verification](../../Tests/Code%20Tests/ENG-021-C1-VERIFY/README.md) · [Owner standalone feedback](../../Tests/Code%20Tests/ENG-021-C1-VERIFY/Lead-Designer-Playtest-2026-12-16.md). Earlier dated checkpoint entries are historical.
