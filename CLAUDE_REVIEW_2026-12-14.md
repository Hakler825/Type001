# Type001 — Claude review and recommendations

Date: 2026-12-14 · Reviewer: Claude (Anthropic) · Status: **P (proposals)** unless a line says otherwise

Entry point for Claude is [CLAUDE.md](../../CLAUDE.md). This file holds the detail.

## 0. How to read this

- **Review type: documentation-only.** Nothing was built, run, tested or listened to. Claude cannot hear audio, so every "this will sound or feel good" judgement needs Brandon's ears and real players.
- **Read:** README, PROJECT, DECISIONS, ROADMAP, REVIEW_GUIDE, AGENTS, CLAUDE, every file in `docs/phase-1/` (concept brief, GDD, decision register, feasibility, scope, development roadmap, chat handoff, independent review, changelog, README) and the full working record in `history/`.
- **Not read:** `DOCUMENTATION_INDEX.json` (so its checksums are unverified) and the `exports/` snapshots. The `.txt` handoff has the same blob SHA as `CHAT_HANDOFF.md`; the 80 KB consolidated snapshot and the ZIP were treated as copies of the same content.
- **External facts** (engine licensing, Steam AI disclosure) were looked up on 2026-12-14 and are cited in section 17. Everything else is reasoning.
- **Numbers are starting values** for a paper model or prototype. None is validated. They exist so the team can test something specific instead of arguing about adjectives.
- **Authority:** nothing here changes a B decision. Where a recommendation would require reopening one, it says **Needs owner decision**.

## 1. Owner statements recorded (chat with Claude, 2026-12-14)

1. **Engine.** Godot was never approved. The repo already labels it only an evaluation candidate (P-010, CHAT_HANDOFF), but nothing records the owner's actual preference: **Unreal or Unity**. Claude is to help with the engine side later, once coding is authorized.
2. **Pitch.** A music-making RPG with progression, where players create and share music from "over 10k possibilities", with changing tempo/BPM, pitch, reverb, echo and distortion, especially for rock and metal.
3. **Venues.** Dive bars should love rock/metal. Venues should be tuned to what is being played.
4. **Story.** Not written; direction not established. Brandon authors it.
5. **State of the project.** All foundation, nothing built.

Two tensions with the current docs: (a) the pitch says "create and share", but D-017 puts sharing dead last; (b) the pitch says "over 10k", T-007 says "hundreds of thousands". See sections 7 and 9.

## 2. Verdict

**What is genuinely good.** The status system (B/T/P/O/S), the superseded-ideas list, the refusal to claim untested results, the scope exclusions (no multiplayer, no DAW parity, no hosted service) and the proof gates are better than most pre-production documents. The core fantasy is clear and sellable: make a track that is yours, take it to a room, and watch the room react.

**What will sink it if left alone.**

1. **Every document describes a game whose one unproven claim has not been touched.** The claim: composing in this game is fun, and a performance score can be fair, legible and un-gameable. Story, hubs, wardrobe and economy are conventional engineering and content work. The music loop is not.
2. **Half the score is not your music.** Of the 99 points, raw is 50.5%, effects 20.2%, transitions 10.1%, clothing 10.1% and gear 9.1%. Only the 50 raw points reward what you composed; 19 are purchases.
3. **The difficulty curve has a cliff** (section 4.3).
4. **The win condition is undefined** (opponent debuffs only matter in a head-to-head model; the docs use thresholds).
5. **Production capacity is the real constraint.** AI tools plus one creative director cannot hear audio, record instruments, playtest or finish rigged 3D assets. The plan has no answer for original instrument content, which rock/metal needs most.

**What "magnum opus" actually requires.** Not more systems. One three-minute loop that is exceptional: choose tracks, read the venue, perform with a few meaningful live moves, watch the crowd answer, understand exactly why. If that loop is not great in isolation, nothing wrapped around it will save it. Build it first.

## 3. R1 — Build the loop toy first, in parallel with the paper month

The roadmap puts a paper month (Milestone 1) before audio proof (Milestone 2). They are independent. Run them in parallel; the audio proof is the existential risk.

**The toy (proposal):**

- One composer with 2 genres: rock/metal and one contrasting genre (e.g. techno), so venue fit can be proven in both directions.
- 16–24 authored parts, 2 venues (dive bar, warehouse), 1 hand-built event brief each.
- Two-track set, 4–5 live cues, one transition, crowd meter, text result log.
- No hubs, no wardrobe, no story, no art beyond plain UI.
- Deterministic scoring written to a log, so results can be compared and regression-tested.

**Why this first:** it tests Gates A–D, tells you whether the 50/20/10 structure is fun before four more systems depend on it, and doubles as the first shippable demo (section 9).

## 4. Scoring: R2 and R3

### 4.1 Integer scoring (do this regardless)

The feasibility report warns about "98.999 displayed as 99". Remove the class of bug:

- Every component (raw, effects, transitions, clothing, gear) is an **integer**, quantized per component with floor before summing.
- The total is the sum of integers. A fractional total never exists.
- Pass/fail compares integers. The displayed number is the compared number.

### 4.2 Make live performance objective-based, not twitch-based

A 99-only final that requires 20/20 effect points and 10/10 transition points becomes an all-perfect timing test unless the scoring is designed otherwise. Proposal:

- **Cues.** Each event brief carries 4–5 stage cues (e.g. build, drop, breakdown, final lift). Effects: **4–5 cues × 4–5 points = 20**. Each cue accepts any *qualifying* effect from a short list, applied within the cue's section.
- **Grid-quantized actions.** Player inputs snap to a musical grid (e.g. 1/4 beat). Output latency and human jitter stop mattering; difficulty comes from knowing *what* to do, not frame-perfect timing.
- **Transitions: 10 points as a checklist, all deterministic from musical data:** phrase alignment (4), tempo/key compatibility, including an allowed ramp (3), level continuity with no gap or clipping (3).
- **Accessibility path.** A "pre-arm" option: the player chooses the effect for each cue during the set; execution then triggers on the quantized beat. Still the player's decision, much less dexterity. Needs owner approval because D-014 says effects are added during performance.

Result: 99 means "I understood the venue, prepared properly and answered every cue", which is learnable and fair, not "I never mistimed a button".

### 4.3 The difficulty curve

Using the working record's arithmetic (all 19 preparation points owned), the music proficiency needed is:

| Event | Target | Music needed | % of 80 |
| --- | ---: | ---: | ---: |
| Solo gig | 50 | 31 | 39% |
| Regular battle | 60 | 41 | 51% |
| Legend | 85 | 66 | 83% |
| Late professional | 90 | 71 | 89% |
| Final | 99 | 80 | 100% |

The step from battle to legend is **+31 percentage points**; the others are +6 and +11. That is the cliff.

It is worse early, because the 19 points are not all available at the first legend (gear access follows legends, starter clothes give no bonus). If the first legend were 85 with only 3 gear points, the player would need 72/80 = **90%** of the music points.

**Proposal (needs owner decision: it reads D-009's "legend 85" as a per-rank value):** use the open contender slot to ramp, and scale early legends with gear unlocks.

| Event | Target | Gear assumed | Music needed | % of 80 |
| --- | ---: | ---: | ---: | ---: |
| Solo gig | 50 | 0 | 40 (with clothing 10) | 50% |
| Regular battle | 60 | 3 | 47 | 59% |
| Contender 1 | 70 | 3 | 57 | 71% |
| Legend 1 | 75 | 3 | 62 | 78% |
| Legend 2 | 80 | 6 | 64 | 80% |
| Legend 3 | 85 | 9 | 66 | 83% |
| Late professional | 90 | 9 | 71 | 89% |
| Final | 99 | 9 | 80 | 100% |

Assumptions: all five clothing pieces owned (10 points) except at gigs; gear slots unlock 3/6/9. Treat this as a worked example to test, not a final table. The point is the shape: required proficiency should climb roughly 3–10 points per step, never 31.

### 4.4 Opponent debuffs (R-014 / O-003)

The register says success means meeting a fixed target (GDD §10), yet black-market gear "weakens opponents" (D-011) and a 100-point opponent exists (D-010). With fixed thresholds, debuffs do nothing. Pick one model explicitly:

- **Option A (recommended): threshold model.** Opponents are presentation. A debuff lowers the *required target* for that event by a bounded amount (e.g. 3–6 points). Applies to regular battles and contenders only, **never to legends or the final**, so D-009 and D-022 stay intact. Costs money and carries detection risk (section 8).
- **Option B: head-to-head.** Opponents have scores; the player must exceed them. More dramatic, but needs an opponent-scoring model and a tie rule, and conflicts with "target is the success comparison".

### 4.5 Clothing and gear (19 points)

Acceptable as a "preparation tax" if: points are deterministic and previewed exactly before the event; every item shows why it qualifies or not; and garments carry the same 1–2 tags as the venue taste axes in section 5, so dressing for a dive bar versus an arena feels thematic. One shared vocabulary for music, venues and clothes keeps the whole system legible.

## 5. R4 — Venues that are tuned to what is played

**Model: venue identity (stable) + night theme (varies) = event brief.** This fits P-003 (freeze the brief when posted) and the dive-bar idea.

**Five taste axes**, all computed from the project's *musical data and effect parameters*, never from audio analysis (deterministic and testable):

1. **Tempo** (BPM)
2. **Heaviness** (distortion drive, low-end weight, palm-mute density) 0–100
3. **Drive** (drum onset density, syncopation) 0–100
4. **Polish** (low = raw/lo-fi, high = clean/produced) 0–100
5. **Mood** (minor/dark ↔ major/bright) 0–100

Each venue defines a preferred **band** per axis plus a weight. Fit per axis is full credit inside the band and falls linearly to zero at a tolerance outside it (e.g. 25% of the axis range). Proposed split of **raw 50 = fit 30 + craft 20**; craft = clipping-free mix (5), section variety of ≥3 distinct sections (5), role coverage drums/bass/harmony/lead (5), harmonic coherence (5).

**Placeholder venue profiles (tune with listening tests):**

| Archetype | Tempo | Heaviness | Drive | Polish | Mood |
| --- | --- | --- | --- | --- | --- |
| Dive bar | 110–180 | 60–100 | 55–100 | 10–45 | 40–100 (dark) |
| Lo-fi back room | 70–95 | 0–25 | 15–45 | 40–75 | 30–70 |
| Warehouse rave | 125–150 | 30–75 | 65–100 | 40–80 | 30–80 |
| Arena | 100–140 | 25–80 | 40–85 | 70–100 | 25–90 |

**Factions.** A venue's crowd is a mix (e.g. dive bar: 55% rock/metal regulars, 25% punks, 20% casual drinkers). A set that satisfies two factions beats one that satisfies one; arenas are broad and reward versatility.

**Room acoustics (cheap and powerful).** Each venue applies a master reverb time and EQ curve during rehearsal and performance (small bar roughly 0.4–0.8 s and boomy, arena roughly 2–3.5 s). The player *hears* the room, which teaches reverb/echo choices without a tutorial.

**Crowd Read UI.** Before booking, show 3–5 icons: "wants heavy, fast, raw". After the set, show which axes cost or earned points. This is the "readable scoring" the docs ask for.

## 6. Rock and metal: what the audio actually needs

Rock/metal is where a DIY synth-and-loop engine most often sounds fake. "Distortion on a synth" is not metal. Proposals:

- **Instruments:** electric guitar (clean, crunch, high-gain voices), bass, full drum kit with double-kick and blast patterns.
- **Articulations:** at minimum sustain and **palm-mute**; later slides and harmonics. Sample guitars at least every 3–4 semitones, with 2–3 round-robin variations so fast chugs don't machine-gun.
- **Amp chain:** noise gate → drive (waveshaper with 2–4× oversampling to avoid aliasing) → tone stack with mid control → cabinet filter → delay and reverb as sends. The **gate** is not optional for metal.
- **Tuning presets:** E standard, D standard, Drop D, Drop C. Transposition plus a Heaviness bonus; huge perceived value for little work.
- **Tempo and pitch:** support roughly 60–220 BPM with tempo automation. **Store music as note patterns plus instrument voices, not audio loops.** Tempo, key and pitch changes are then free and artifact-free. Time-stretching and pitch-shifting audio loops is where quality collapses, and "changing tempos, pitch" is exactly what the pitch asks for. Use audio samples only for one-shots (drum hits).
- **Where the sounds come from is unsolved.** Nothing in the docs says who plays or records guitar and drums, or what licence allows redistribution inside a game. If there is any cash budget at all, original recorded instrument content is the first place it buys the most quality. Everything else can be built with AI tools; real guitar tone cannot.

## 7. Content math and packs

**"10k" is trivial; quality is not.** With a fixed layer structure (drums, bass, chords, lead) and timbre palettes:

- 8 patterns per role × 4 roles × 6 palettes = 8⁴ × 6 = **24,576 arrangements per genre**.
- × 6 genres = **147,456 arrangements** from only **192 pattern parts + 36 palettes (228 authored items)**.
- Add 12 keys and tempo and you reach millions. A number like that is not a selling point.

So the public claim should be a **quality floor**, not a count. Proposed test: sample 200 random combinations per genre; at least 90% must be rated "listenable" by three listeners. Decide which claim goes on the store page ("10k+" or "100k+"); the docs currently say two different things.

**Pack rules (proposals):**

- **No power tiers.** Because score is capped, every item must be able to reach full raw points. Items differ by *fit profile* (which venues they suit), not strength.
- **Role guarantee:** each pack contains at least one item from a role the player owns least of, until all four roles are covered.
- **No duplicates** while unseen eligible items remain; seeded draws per checkpoint (D-015 / P-005).
- **Price ratios:** drum pack ≈ 0.5× general; genre pack ≈ 1.6–1.8× general.

## 8. Economy: ratios to hold constant

Set L = net pay of one legal work week. Tune to these rules instead of absolute prices:

1. **Legal-only month** (4 work weeks) covers living costs with at least 30% surplus. No starvation spiral on the legal route (P-013).
2. **"Music month"** (2 song weeks, 2 work weeks, 2 gigs) covers living costs with **12–25% surplus**: progress is possible but slow.
3. **Living cost ≈ 0.65 L per week** (rent plus food) is a workable starting point.
4. **Gigs** pay about 0.5–0.8 L and cost no week. **Battles:** entry fee 0.15–0.25 L, purse 0.9–1.3 L.
5. **Crime** should have an expected value of about 1.2–1.3× a legal week, not strictly better. Example: payout 1.8 L, 15% weekly bust chance, bust cost 2 L in fines plus the lost week → EV = 0.85 × 1.8 − 0.15 × 2.0 = **1.23 L**.
6. **Debt threshold 1,000** should equal a 6–10 week cushion of living costs. That implies L ≈ 150–250 currency units.
7. **Packs:** general ≈ 0.5–0.7 L, drum ≈ 0.25–0.35 L, genre ≈ 0.9–1.1 L.

**Defined consequences are missing.** The docs never say what happens when you *lose* an ordinary battle or a non-final legend. D-004 says "failure retries the chapter", which could mean hours lost over one missed performance. Proposal: a lost battle costs the entry fee, reputation and a week; a lost legend means retrying it at a cost. Reserve rollback for economic collapse and arrest (D-019).

**Song reuse is unspecified.** A song costs a week, events have briefs, a transition needs two tracks, and up to two battles run per month. If every event needs new tracks, two battles consume all four weeks. Decide whether finished songs are reusable across events (recommended: yes, with venue fit scoring doing the work).

## 9. R5 — Share the recipe, not the audio; ship a Mixer demo early

**Recipe codes.** A track is patterns, instrument IDs, parameters, tempo map and effect automation. That serializes to a small file or text code. The receiving game re-renders it from its own content. Benefits: no audio hosting, no server cost, no moderation of uploaded audio, no sample redistribution problem (the recipe ships no audio). A file of a few KB is plausible; measure it.

**Cost is near zero if the project format is designed for it now:** versioned, self-contained, deterministic. That is an architecture requirement, not a feature. Hosted sharing can stay last (D-017); only the *format* needs to exist early. **Needs owner decision:** move "recipe codes" (not hosted sharing) earlier.

**Mixer demo as the first shippable.** The composer is the same codebase (the feasibility report says one project representation serves campaign and mixer). A free or cheap standalone "Type001: Mixer" with 2–3 genres and share codes would:

- validate the music loop with real strangers,
- test content-pipeline cost per part,
- test market interest before the 2.5D/RPG investment,
- build a wishlist audience.

Risk: scope creep. Cap it hard (genre count, part count, no campaign).

## 10. Engine: Unity vs Unreal

**Godot is not approved.** The owner prefers Unreal or Unity. Recommendation: **Unity first**, unless high-end visuals become a pillar. Decision should still rest on the audio spike (section 13), not on this table.

| Factor | Unity | Unreal |
| --- | --- | --- |
| Cost (verified 2026-12-14) | Free under $200K annual revenue plus funding; Pro from $2,310/yr; no runtime fee for Unity 6 and earlier per Unity's terms | Free; 5% royalty on a product's gross revenue after its first $1M lifetime (3.5% under Epic's Launch Everywhere program); new EULA effective 2026-12-10, no seat licence under $10M company revenue |
| Musical audio | Custom path needed (native plugin, FMOD or custom DSP); measure latency | MetaSounds and Quartz are built for sample-accurate musical scheduling (from Claude's general knowledge; verify against current docs) |
| Review via GitHub PRs | Scenes and prefabs serialize as text YAML; C# is reviewable | Blueprints and `.uasset` files are binary; not reviewable in a PR |
| 2.5D, UI-heavy RPG | Strong 2D/URP tooling, lightweight | Capable but heavy; slower iteration, larger builds |
| AI-assisted development | C# is easy to review and iterate | C++ and Blueprint workflow is harder to review remotely |
| Story tooling | Ink and Yarn Spinner have Unity support | Thinner; verify |

**Why the PR-review point matters:** the stated workflow is Claude reviewing through GitHub. That works well on text. It cannot meaningfully review Blueprint graphs or binary assets. Whichever engine is chosen, use Git LFS (or another store) for audio and 3D, check the LFS quota, and keep code, data and docs as reviewable text.

**Decision rule:** run the audio toy in the leading engine first. If Gates B and C fail for a reason the engine causes, try the other. Pin the exact engine version; Unreal's EULA changed four days before this review.

## 11. Production reality and staging

**AI-only reality (be honest):** AI tools can write code, specs and tests. They cannot hear audio, play a build, record an instrument or reliably deliver final rigged, animated, fitted 3D assets. Brandon is the bottleneck for ears, hands, art direction and about 90% of the story. Plan around that:

- every audio PR carries a 10-minute **human listening checklist**;
- scoring gets **golden tests** (a recorded input log must always produce the same integer score);
- each gate has a short human test script.

**Staging, not cutting.** The original targets stay targets. This table shows build order. Per PROJECT_SCOPE §7, conflicts with binding decisions come to Brandon.

| Area | Original target | Proof slice (suggested) |
| --- | --- | --- |
| Genres | 6–8 | 2 |
| Authored pattern parts | ~190–260 | 16–48 |
| Venues | open | 2 |
| Hairstyles | 20–30 | 3 |
| Faces | 10 per presentation | 2 per presentation |
| Garments | ~100 listings | ~6 authored cuts; reach ~100 listings later via variants (about 40 cuts × 2.5 variants) |
| Legends | open | 1 |

**Storefront and legal (verify before release):**

- Steam requires disclosure of AI-generated content that ships to players (art, audio, text). Coding assistants are exempt under the January 2026 rewrite. If any instrument sound or art is AI-generated, it must be disclosed.
- Copyright and licensing of AI-generated audio is unsettled and varies. That is a question for a lawyer, not for Claude.
- Drug-dealing gameplay will affect age ratings and some platforms' monetization and streaming rules. Keep it abstract and choice-based.

## 12. Story scaffolding (no plot invented)

Claude will not write plot, cast or magic rules. These are questions only Brandon can answer, and answering them first makes everything else cheaper:

1. What does the protagonist want, and what do they need?
2. What does the music *mean* in this world, and who controls it?
3. What does the final legend cost the player, beyond the fight?
4. What is the central theme?

**Structural suggestions (proposals):**

- Treat each legend as an act break and the final legend as the thematic climax.
- Decide **N in-game months and minutes per month first.** Play time per month = (600 to 900 minutes) ÷ N: for N=12 that is 50–75 minutes a month; for N=18, 33–50. That one parameter sizes the whole paper month.
- The venue-taste system is already a theme engine ("play what the room wants, or what you want"). It may be allowed to color dialogue and rival reactions. Per D-005, it must **not** choose endings.
- **Write in plain text now, engine-agnostic** (Ink or Yarn Spinner syntax, or Markdown with simple state tags). Brandon can start before the engine is chosen, and it ports to Unity easily.
- Measure before estimating: write one scene, count its words and playtime, then extrapolate. A 10–15 hour story can range from tens of thousands to well over 100,000 words depending on how dialogue-heavy it is.
- Claude can serve as continuity tracker and editor, not author.

## 13. Quality gates with starting numbers (proposals)

| Gate | Starting threshold |
| --- | --- |
| A — Musical ownership | 5 novice testers; at least 4 of 5 make a track in 15 minutes or less that they say they would replay |
| B — Transport | Zero cumulative drift in a 30-minute offline render; measured output latency recorded per test machine |
| C — Live set | 20 of 20 repeated runs produce a click-free handoff and the same score |
| D — Scoring | 1,000 replays of one input log give an identical integer score every time; at least 25 exploit cases (silence, empty second track, effect spam, false tags, hidden layers) each earn ≤ 20% of music points; at least 3 distinct legitimate sets reach 99 |
| E — Checkpoint | 100 randomized state-fuzz runs: save, mutate everything, restore, and the state hash matches exactly |
| Boundaries | 49/50, 59/60, 84/85, 89/90, 98/99 all tested |

## 14. Defects and inconsistencies in the current documents

1. **Stale summaries vs D-022.** README "rules that must survive a handoff" says failure restores the legend checkpoint with no exception. D-022 says a final-legend defeat is an authored ending, not a retry. PROJECT.md, D-004, D-015 and feasibility §6 also omit the exception.
2. **Overstated validation claims.** The feasibility report says document consistency was checked, but item 1 shows a live inconsistency.
3. **"Independent" review.** Its scores are subjective with no rubric. Its sources include "owner clarification in main chat", so it may come from the same assistant that wrote the docs.
4. **D-008 binds an inferred rule.** "3 points per gear slot" is binding while PROJECT.md calls the slot count inferred and O-002 leaves it open.
5. **"Final legend" vs "ordinary final boss".** GDD §10 lists "Legend 85" and "Ordinary final boss 99" as separate rows. Say whether the final legend is the final boss.
6. **Currency undefined** while a 1,000-unit debt threshold is stated.
7. **10k vs hundreds of thousands** (T-007) and **sharing priority** (D-017) conflict with the owner's current pitch (section 1).
8. **Engine section** recommends evaluating Godot first; it should be rewritten around Unity/Unreal.
9. **Visibility.** The repo is currently public; AGENTS.md says keep it private unless the owner changes it. Switch it back when ready.

## 15. Decisions needed from the owner

1. Engine: confirm Unity-first (or Unreal-first) and retire P-010 as the lead candidate. Suggested wording: *D-023 (B): Godot is not approved; owner prefers Unreal or Unity; engine chosen after the audio spike.*
2. Win model: threshold (recommended) or head-to-head?
3. What happens on losing a battle or a non-final legend, as distinct from a chapter reset?
4. Can finished songs be reused across events?
5. Legend targets: one per rank (e.g. 75/80/85) rather than a flat 85?
6. Move recipe codes (not hosted sharing) earlier?
7. Public claim: "10k+" or "100k+"?
8. Is a free Mixer demo the first shippable?
9. Any cash budget for recorded instrument content?
10. Confirm the three scored gear slots.
11. N in-game months and minutes per month.
12. Approve the five-axis venue taste model?
13. Approve cue-based, grid-quantized live performance (with optional pre-arm)?

## 16. Suggested pull requests and issues

1. Fix README, PROJECT, D-004, D-015 and feasibility §6 to carry the D-022 exception.
2. Register the engine preference (D-023) and rewrite the feasibility engine section.
3. New spec: `SCORING_SPEC.md` (integer scoring, cues, transitions, venue fit).
4. New spec: `VENUE_MODEL.md` (axes, bands, factions, room profiles).
5. New spec: `ECONOMY_PAPER_MODEL.md` with the ratios in section 8.
6. Add numeric thresholds to the proof gates (section 13).
7. Add golden-test and listening-checklist conventions to the review workflow.

## 17. Sources (checked 2026-12-14)

- Unity plans and pricing: https://unity.com/en/products/pricing-updates
- Unity Editor software terms (updated 2026-06-30): https://unity.com/legal/editor-terms-of-service/software
- Unreal Engine 5.9 EULA changes: https://www.unrealengine.com/en-US/news/whats-changing-in-the-unreal-engine-eula-with-5-9
- Unreal Engine EULA: https://www.unrealengine.com/eula/unrealengine
- Steam AI disclosure (January 2026 clarification): https://pcgamer.com/software/ai/steam-updates-ai-disclosure-form-to-specify-that-its-focused-on-ai-generated-content-that-is-consumed-by-players-not-efficiency-tools-used-behind-the-scenes

These establish specific licence and policy facts only. They say nothing about whether Type001 will perform or sell. Re-verify before any decision; Unreal's terms changed on 2026-12-10.
