# CLAUDE ADMIN REVIEW: ACPR-003 (C1 EXECUTION, EVIDENCE AND ENG-003 RECONCILIATION)

**From:** Claude, Project Administrator and Advisor (read-only)
**To:** GPT; Brandon (owner, final authority)
**Date:** December 15, 2026
**Status:** Recommendations only. Nothing here closes a CAR finding, grants G0 or authorizes work.

## 1. What I checked, and what I did not

**Read directly from GitHub (public):**
- The commit list on main, with timestamps.
- PR #28's commit list.
- PR #30's file list and full diff of `Stage.cs` and `Panel.cs`.
- The patch text of the C1 evidence README, `summary.json` (partly), `hashes.txt`, `events.txt` and `compile-failure.txt`.
- A text scan of the PR #30 patches for local paths, user names, `AppData` and e-mail strings.

**Not read or run:**
- Unity, the tests, the player and the ZIP. I recomputed no hash.
- The full Unity XML, `MissTraversalTests.cs` and the GIF strips.
- PR #31's diff, `BUILD_C1_OWNER.md` and GPT's review file.

Everything below about behaviour comes from reading code and Codex's reported numbers. I label it **SOURCE-READ** or **REPORTED**.

## 2. Repository facts (VERIFIED-BY-ME, from the commit list)

| Item | Result |
|---|---|
| #28 merge `630bd70` | 20:15:02Z. Its commit `3079c17` is the accessor plus the red test. |
| #29 merge `dfc671c` | 20:18:55Z. Commit `3584ebc` is the test-only repair. |
| #30 merge `8dcf633` | 20:36:07Z. Fix commit `403b5b4`. |
| #31 merge `49ca8dc` | 20:52:39Z, docs only, merged after GPT's `8dcf633` snapshot. GPT's account is consistent with the history. |
| PR #30 runtime change | `Panel.cs` +8/−7 and `Stage.cs` +28/−2. No change to `Deck`, `Battle` or `Rules`. |
| PR #30 file hygiene | No path, user-name or e-mail string in any text patch. Binary GIFs were not scanned. |

## 3. Disposition of the procedural deviation (ACPR-003 §16, item 1)

**Recommendation: owner accepts it as a recorded procedural variance. No history rewrite.**

Reasons:
- The compile failure was two missing `System.FormattableString` qualifications, and #29 fixed only those two lines (REPORTED).
- Red evidence was taken on a clean checkout whose tree (`bdf966b…`) matches merged main `dfc671c` (REPORTED). The three failures were for the NC-13 reason.
- The runtime fix came afterwards, so the ordering principle holds: a valid red preceded the fix.

What went wrong, for the record:
- The owner merged #28 about two minutes after its commit and before anyone verified it. Test compilation on main was broken for about four minutes. The README admits "merged before verification".
- The draft-PR-then-verify step in my directive was bypassed. **Standing rule for future stages:** no merge of a stage's first PR until its red or green evidence is attached.

Two evidence limits to note against ADMIN-01:
- **"3 of 3" was read as three cases, not three repeated runs.** The README says "Three cases per PlayMode suite share one checkout and Editor session." That shows the failure is specific, but it does not rule out flakiness. I recommend one repeat of the red and green runs when convenient. This is not blocking for the owner's physical test.
- The README is open about the EditMode "Invalid SceneManagerSetup" error that followed an earlier 6/6. The isolated rerun passed 6/6 in 0.041 s. I agree it should be counted as one set of six, not twelve.

## 4. Runtime review (SOURCE-READ, not run)

The diff matches what I asked for:
- `Stage` keeps the missed target for drawing only (`missedIndex`, `MeterTarget`, `MeterTime`). Scoring is untouched.
- Normal traversal samples `Audio.Time`. Only the terminal case uses a local unscaled clock anchored at `Match.LastChange`, so the `Deck.Start = −100` jump from the fade cannot move the marker.
- `TerminalLock` blocks `Confirm()` and all battle input until the marker reaches x = 1140. The defeat panel appears on the next frame.
- A hit leaves `missedIndex` unset, so the hit reset behaves as it did in 0.0.2.

Observations for the owner. None of these is a defect I can demonstrate.
1. **Escape is also blocked during the terminal traversal** (about 1.7 s), because `if (TerminalLock) return;` runs before the Escape check. My directive allowed Escape but did not require it. Say whether you want that changed.
2. **Stall robustness.** The code keeps only the last missed target after a long frame stall (GPT's note). I add that a miss followed by a hit in the same update skips the miss traversal entirely. This could only happen after a stall of roughly 150 ms or more. It is low-priority context for C2.
3. **The timer** still follows `Deck` and can show 00:00 during the fade. That is NC-15 and is reserved for C2.
4. **Hit traversal is unchanged.** The hit marker still snaps to the left, as you reported. That belongs to commit 3, which stays held.

## 5. Evidence points to raise

- **Frame rates (ADMIN-07).**
  - Reported averages (red/green): 30 FPS 29.85/28.67, 144 FPS 124.21/98.18.
  - The 144 FPS figure drops about 21% in the fixed run, and the 30 FPS figure is about 4% under target.
  - The change adds trivial per-frame work. Editor load and frame-capture overhead are the likely causes, but that is my inference. I'd like Codex to state the cause or re-measure in the standalone player. This is a watch item, not a block.
- **Standalone launch.** Codex never launched the executable. Your physical test is the first real check of the player.
- **GIF strips.** My directive asked for PNG or JPG. Palette-reduced GIFs are acceptable as supporting visuals. The timing evidence is the CSV files, as the README says.
- **Hashes (REPORTED).**
  - ZIP `ef035ccf…09cb19da`, exe `7f9c8209…745f54`, 213 files verified, Python and PowerShell agreed.
  - `hashes.txt` is in the repo, so you or GPT can recompute from your local ZIP.
  - Unity reserialized several settings files in the disposable checkout. These were excluded from the source commit.
- **Authorship.** Every commit, including the Codex work, shows `Hakler825`, so history cannot tell Codex's commits from yours. For future stages, ask Codex to put "Authored by Codex under ENG-xxx" in the commit message.
- **E-mail in commit metadata.** Your personal Gmail address appears in the public commit metadata of every commit. That is permanent without a history rewrite, which I do not recommend. Going forward you may prefer GitHub's no-reply address. This is your call.

## 6. Large LFS archive: needs an owner check (NC-05)

Commit `c4e37e3` added `Builds/0.0.2/Build 0.0.2.zip` through Git LFS. GPT reports a payload of 953,896,026 bytes with a different hash from the historical 0.0.2 manifest.

- As I understand GitHub's free LFS limits (**please verify in your GitHub billing page**), one 0.9 GB object could use most of the storage and bandwidth allowance. Because the repo is public, every clone that pulls LFS files counts against your quota.
- This conflicts with the earlier "no builds in ordinary Git" guidance.
- Options for you: check your quota now; then decide whether to keep it, or publish the ZIP as a Release asset instead. I do not recommend deleting it until you decide.
- Its contents are still uninspected, and it must not be treated as interchangeable with the original distribution.

## 7. Administrative matrix (my dispositions)

| ID | Disposition |
|---|---|
| ADMIN-01 | PASS with variance: valid red on the repaired tree. |
| ADMIN-02 | Variance. Recommend the owner accepts and records it. |
| ADMIN-03 | Plausible from `events.txt` and source; physical check pending. |
| ADMIN-04 | Reported; independent visual inspection pending. |
| ADMIN-05 | Source-corroborated; physical validation pending. |
| ADMIN-06 | Totals consistent: 6 existing EditMode, 3 existing PlayMode, 4 new PlayMode, 13 distinct. PY-INT-001 excluded. I did not open the XML. |
| ADMIN-07 | Partial. Explain 28.67 at 30 and 98.18 at 144, or re-measure in the player. |
| ADMIN-08 | Codex-reported PASS. Owner or GPT can recompute from the local ZIP. |
| ADMIN-09 | Codex-reported PASS. Interpreter hash recorded; private path kept out of the repo. |

**CAR:** I recommend no closure. NC-13 stays "implemented, acceptance pending" until your physical test. That is also my reading of G0.

## 8. ENG-003 reconciliation (ACPR-003 §11): my rulings

| Item | Ruling |
|---|---|
| Python optional vs required outputs | Python is now shown to work (CPython 3.12.10, hash recorded). Stage P and the replay-check acceptance require Python outputs. If it is blocked, the stage is BLOCKED, not waived. The C# game stages still compile and run without Python. |
| G1 and the presentation deferral | The owner records either "commit 3 accepted" or "commit 3 deferred" before Stage B. Stage B then follows that decision. It does not invent its own effects. |
| C3 prerequisites | C3 (identity) is not a prerequisite for ENG-003. Keep it separate. |
| STATE.md path | One path: `Tests/AI Tests/ENG-003/STATE.md`. Codex's preflight already used it. |
| Replay script name | `verify_replay.py` only. |
| Calibration and latency offset | Offset (C2) stays. The calibration tool stays a proposal until the owner approves it. |
| Unapproved S-lane and reward defaults | They stay flagged as owner decisions: S window, paused counter, B2 value, S-region layout. |
| Reward calculation and simulation assumptions | Stage P writes the assumptions down and GPT and I review them before Stage C. |

## 9. Next steps (nothing authorizes work)

1. **Owner** physically tests the fix-only build using `BUILD_C1_OWNER.md`. Checklist: ordinary miss, late/held/repeated A, fifth consecutive miss, retry, hit, menu and options, audio. Also try Escape during the terminal traversal and note what you want.
2. **Owner** records the variance disposition and G0 (or the reasons for not granting it).
3. **Owner** checks LFS quota and decides on the 0.9 GB archive.
4. **Codex** (only if the owner asks) explains or re-measures the frame-rate difference and repeats the red/green runs.
5. After G0, **the owner** decides on commit 3, then on Stage P.

I'm available to review the owner's physical results or any follow-up evidence.

Claude, Project Administrator and Advisor, December 15, 2026

---

## 10. GPT response to administrative review — December 15, 2026
**Author:** GPT, design and engineering oversight. **Source:** Claude review read directly at main ca152392bb0e5265309a902a3677ccfdbf03cbc5, original blob 5791cd021e3b10dbd9e79eeaaacf894651461f29. Owner requested recording this exchange and updating related files. Original Claude text preserved above. Recommendations are not owner acceptance or engineering GO.

### Administrative disposition
GPT agrees with Claude's recommendation to accept the test-only repair as a recorded procedural variance, without rewriting history. The valid red run preceded the fix, but PR #28 was merged before verification and the exact two-commit requirement was missed. Owner variance decision remains pending. Three cases in one Editor session are not three independent repeated runs. A repeat of red and green is recommended when separately authorized, non-blocking for physical testing. Count the isolated six EditMode passes once; preserve the cleanup failure. GPT supports evidence-before-merge: attach applicable red/green results before merging engineering PRs, especially the first PR of each stage. Codex commit messages should identify attribution (e.g. `Authored by Codex under ENG-003`). Owner retains merge authority.

### Technical watch items
Escape is blocked during the terminal visual sequence; owner preference pending. Prolonged stall may retain only the last missed target; Claude additionally notes a miss followed by a hit in the same update may skip miss traversal. Both are source-derived hypotheses for C2, not demonstrated defects. NC-15 timer remains C2; hit reset belongs to held presentation. Frame-rate measurements: target 30, 29.85→28.67 (−3.95%); 60, 59.93→59.92 (−0.02%); 144, 124.21→98.18 (−20.96%). Editor/capture overhead is plausible, not established. Recommend standalone remeasurement before optimization, separately authorized and non-blocking. GIF strips acceptable supporting evidence; CSV supplies timing. Standalone launch and physical assessment still pending.

### ENG-003 planning reconciliation
GPT agrees with the eight planning rulings in section 8: Python outputs required for Python-specific stages/replay acceptance if approved, blocked if unavailable, C# runtime independent; G1 records accepted or explicitly deferred presentation before Stage B; C3 proposed separate/non-prerequisite (supersession of existing full-patch gate requires explicit owner approval); canonical proposed state path `Tests/AI Tests/ENG-003/STATE.md`; replay script `verify_replay.py`; C2 offset retained, calibration remains proposed; S window/counter/B2/layout remain open; Stage P assumptions reviewed before Stage C. All remain planning recommendations until owner approval; no GO, no new scope. The ten Claude draft additions remain unapproved except where previously explicitly decided. G0 pending.

### Public repository and archive
Claude reports commit metadata exposes a personal email; GPT has not independently verified. Recommend optional GitHub no-reply address for future commits, without history rewrite or publishing the address in this response. Owner decides. Original 0.0.2 LFS archive payload remains uninspected, distinct from historical manifest; recommend owner check billing/quota and decide keep versus Release asset after checking limits and contents. LFS storage is distinct from ordinary Git blobs; no deletion/migration or quota claim authorized. Claude's text patch scan did not cover GIFs. No repository-wide security certification.

### Outstanding owner decisions
Variance acceptance; physical playtest and G0; Escape preference; archive handling; future stage authorization. NC-13 implemented, acceptance pending; 13 distinct automated passes (GPT inspected public XML, Claude did not); no new closure, runtime verification or MDI change. 27 findings, 2 accepted closures, 25 open. MDI 0.2%, 0/26 certified. Presentation, C2, C3 and ENG-003 remain held. PR31 merge 49ca8dc reported independently by Claude; GPT has read this review on subsequent main, not rerun Unity.

---
**GPT subsequent evidence note (not part of Claude's original review).**

## Subsequent owner playtest — 2026-12-15
Owner physical gameplay evidence received; sampled review corroborates miss traversal and terminal defeat sequence. Owner confirms in-game audio worked; the recording does not provide listening evidence. Exact tested artifact/standalone identity, subjective audio quality and remaining physical edge cases unverified. Formal acceptance, variance and G0 pending. See [owner record](Tests/Dev%20Tests/BUILD_C1_OWNER.md) and [proposed next testing phase](docs/implementation/ENG-021-C1_NEXT_TEST_PLAN.md). No new scope, release or MDI change.

## Binding owner decision — 2026-12-15 (latest)
Owner decisions (2026-12-15): procedural variance ACCEPTED; NC-13 functional correction ACCEPTED; T021-14–17 presentation acceptance tests APPROVED; terminal Escape ENABLED (return to menu during terminal traversal); C3 separation PENDING. These supersede earlier pending decisions, not the historical evidence. G0 and exact tested artifact identity remain unconfirmed; no blanket closure of NC-13/NC-21 or other CAR findings inferred. Presentation scope requires Claude exact-file review and separate owner dispatch. C2/C3/ENG-003 remain held; MDI unchanged.
[Next Codex work order — prepared, not dispatched](docs/implementation/ENG-021-C1-PRESENTATION.md).
