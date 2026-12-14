# Type001 — Technical Feasibility Report

Foundation draft v1.0 · 2026-12-14

## 1. Assessment

**The core is technically plausible, with several high-risk systems still unproven.** Calendar progression, authored dialogue, fixed gear unlocks, and complete checkpoint snapshots are conventional software problems. A flexible musical editor, synchronized live effects and two-track transitions, believable automatic scoring, and adjustable characters with a substantial wardrobe require focused evidence before committing to the full campaign.

No engine, language, plugin, audio framework, or art pipeline has been approved. No playable prototype, audio benchmark, save/load test, asset fitting test, route test, or user study has been performed. The score arithmetic and document consistency are the only checks completed during Phase 1.

Resources are AI tools and tokens plus Brandon's creative direction and eventual hands-on acceptance. Claude is intended to review progress through GitHub. This resource statement is not a costed staffing plan or proof of throughput. No paid asset, contractor, or hosted-service budget is committed, and no reliable delivery date can be stated.

## 2. Engine evaluation candidate

**Proposal: evaluate Godot first, without selecting it yet.** Its official licence permits commercial use under MIT terms, with notices required when distributing the engine. [S1]

Official documentation describes runtime audio generation, but cautions that this generator is better suited to C# or compiled extensions for performance. [S2] Its synchronization guide discusses buffered playback and output latency. [S3] Its asset documentation describes glTF scene import. [S4]

These facts support a small evaluation, not a claim that Godot already solves Type001. The inference that it may suit an AI-assisted, low-cash 2.5D project comes from the proposed requirements. The audio and art proof gates must settle the choice. No current engine release number is pinned; the stable documentation alias can change, and the synchronization guide displays a version-update caveat. Verify APIs against the exact version used in the later evaluation.

If the candidate fails, identify whether the bottleneck is the audio design, implementation language, content, or engine before changing foundations. Do not reopen the approved game direction merely to accommodate an untested tool preference.

## 3. Proposed architecture

Use explicit modules and versioned data rather than allowing calendar, audio, story, and scoring to modify one another directly.

| Module | Responsibility | Important boundary |
| --- | --- | --- |
| Musical transport | Musical time, tempo, sections, scheduled events | Audio timing is the master for musical actions; rendering frames are not the musical clock |
| Composer | Notes, patterns, instruments, arrangement, editor history | One project representation supports both campaign and mixer creation |
| Audio renderer | Voices, buses, effects, crossfades, output protection | Avoid allocations, file access, and unrelated game simulation in timing-critical processing |
| Performance rules | Raw/effect/transition contributions, event target, result explanation | Inspect actual audible actions; do not award score for tags alone |
| Career simulation | Four-week months, jobs, money, food, debt, bookings | Changes flow through defined actions with explicit time/currency costs |
| Story state | Conditions, dialogue outcomes, relationships, endings | Ending selection follows authored story decisions |
| Content catalogue | Sound definitions, patterns, packs, gear, garments, event briefs | Stable identifiers and explicit versions support saves and reviews |
| Campaign persistence | Complete legend snapshots, normal session recovery | Rollback restores campaign data and referenced song versions together |
| Mixer profile | Cross-career sound collection and mixer projects | Persistent profile data cannot silently become campaign-owned content |
| Presentation | 2.5D scenes, actors, UI, crowd and stage effects | Visual spectacle reflects the underlying result rather than inventing a different outcome |

This is a recommended decomposition, not implementation code. The exact number of services/classes and file layout should follow the chosen engine and smallest useful proof.

## 4. Audio strategy

### Musical representation

Store musical intent as editable patterns, note events, instruments, sections, effect plans, and references to original audio where needed. Separating pattern data from timbre increases useful combinations without requiring a separate rendered file for every result.

Use one transport for both prepared tracks. Schedule phrase changes and transitions against it. UI indicators should use the audible playback position, with latency accounted for, rather than assuming that pressing play immediately produces sound.

### Sound creation

The original palette can combine authored synthesis presets, drum design, editable musical progressions, and original recordings when justified. The exact synthesis methods and content quantity remain open. Instrument authenticity, especially for rock, is an audio-content problem that cannot be solved by changing a genre label.

Do not implement every oscillator, sampler, resampler, effect, file format, and streaming component from first principles merely because FL Studio was removed. The approved requirement is independence from FL Studio and development of Type001's own music feature and original content. Any external component still needs a suitability and licence check before adoption.

### Effects and transitions

Start evaluation with a small proposed subset of effects that serve different musical purposes. The final list is open. An effect must be audible and contextually relevant to earn contribution. Avoid making effect repetition or maximum intensity an automatic scoring strategy.

The two-track path needs simultaneous audio availability, level control, phrase alignment, suitable supported tempo ranges, and dependable transitions. Preload essential material before a performance; avoid loading a new instrument synchronously at a critical handoff.

Near-unrestricted editing increases the supported input space. State explicit limits for tempo range, polyphony, layers, track duration, supported transformation quality, and automation density after measuring a proof. No limits are approved yet, and no promise of universal musical compatibility is justified.

## 5. Scoring feasibility

Approved budget: raw 50, live effects 20, transitions 10, clothing 10, gear 9, total 99. Exact subchecks are still open.

Automatic assessment can credibly evaluate defined behaviours in Type001's own editor: use of a requested musical role, audible activity, phrase changes, transition completion, supported musical alignment, and technical delivery. It cannot credibly claim to determine universal artistic greatness.

The raw material in both tracks must meet the event context, while raw contribution remains capped at 50 across the set. Choose an aggregation method that prevents a very short compliant section from masking an unsuitable performance.

Effects and transition events need timestamps and relevant parameters so results can be reproduced and explained. Clothing and gear checks should remain distinct from sound analysis. Make all contributions sum to the displayed total exactly.

**Final-boss risk:** only a perfect 99 wins. Define completion conditions with achievable tolerance bands and several valid solutions, not hidden floating-point precision or subjective preferences. An implementation that displays 99 but rejects the player because its internal number is 98.999 is unacceptable. Exact scoring representation, rounding, and comparison rules must be specified before coding this rule.

**Sabotage risk:** opponent debuffs and fixed event thresholds are not yet reconciled. Final 99 and rare scripted opponent-100 events must not be silently bypassed. Define a formal opponent/target model before implementing black-market modifiers.

## 6. Exact checkpoint design

The latest instruction removes the complicated retained-choice system. Capture the complete campaign after each legend, including campaign project versions and random-generation state. Reset replaces the current campaign with that snapshot. Later choices can change.

Critical engineering recommendation: mutable song files must not overwrite the versions referenced by a checkpoint. Use snapshot-contained project data or immutable/versioned project objects with a manifest. Restoring an old money value while loading the newest version of a song would violate the approved rule.

Proposed save contents: schema version, content-catalogue version, career ID, calendar, economic values, inventory, fixed gear unlock state, pack seed/cursor, events, qualification progress, story/relationship flags, NPC outcomes, appearance/loadout, and campaign project references. The exact schema remains open.

Write a new checkpoint completely and validate it before promoting it to the active fallback. Keep a recoverable previous valid copy. Crash recovery should not partially replace a legend checkpoint. These are reliability recommendations for later implementation.

Separate profile state includes mixer projects and the persistent cross-career sound collection. The current interpretation is sounds actually acquired, even if later lost from the campaign. Catalogue entries need stable identity or a durable generation recipe so those sounds remain reproducible after a campaign rollback.

## 7. 2.5D and asset workflow

2.5D is selected; the exact actor pipeline is not. Candidate: layered environments with controlled cameras and stylized 3D actors. Shared rigs and authored garment cuts can reduce duplicated facing and animation work while retaining body adjustments.

Key asset proof: a representative body, the proposed morph ranges, several incompatible-looking garment cuts, hair/accessories, exploration motion, and stage animation. Clothing needs matching deformation and coverage rules; a common skeleton alone does not make it fit.

There is no existing verified model, wardrobe, animation library, or production art pipeline. AI-generated concepts do not establish availability of compatible final 3D assets. Define how editable assets are created, reviewed, and reproduced before approving the original customization counts.

## 8. Proposed proof gates

All gates below are future acceptance criteria. None has passed.

| Gate | Proof | Proposed pass condition |
| --- | --- | --- |
| A — Musical ownership | Small composer with editable patterns and contrasting sounds | Brandon can produce audibly different short arrangements without changing software; novice feedback identifies meaningful control |
| B — Transport | Layered playback, tempo changes within supported limits, live controls | Measured timing remains stable over a representative 30-minute session; no cumulative musical drift or audible discontinuity under the declared test load |
| C — Live set | Two prepared tracks, effects, and handoff | Both tracks remain usable, score-affecting actions are audible, and repeated actions reproduce the same score |
| D — Scoring | Known good and intentionally broken performances | Silence, inaudible required parts, spammed effects, empty second tracks, and misleading tags do not obtain full score; several legitimate sets can reach 99 |
| E — Checkpoint | Purchases, songs, choices, and arrest after a legend | Reset restores the exact checkpoint campaign; profile mixer state stays separate; no newer song version leaks into the restored campaign |
| F — Calendar/economy | Paper model followed by a small simulated month | At least one intended legal progression route works; deadlines and first two-track preparation are feasible; losses produce defined recovery |
| G — Customization | Body adjustments, representative garments, hair and motion | Supported combinations meet a documented visual standard at the declared cameras; fitting work per item is measured |
| H — Chapter slice | One connected section with work, story, creation, gig/battle, legend and reset | The whole loop is understandable, saves correctly, and supports useful feedback before expanding content |

Exact timing tolerances, supported hardware, audio devices, and acceptable visual defects must be declared during evaluation. Hardware-independent low-latency promises are inappropriate. A script report is not a substitute for listening to the result.

## 9. Quality assurance plan

Use focused automated tests for arithmetic, calendar transactions, pack determinism, checkpoint identity, story conditions, and score-cap invariants. Use hands-on listening and target-player feedback for musical quality, guidance, perceived fairness, and engagement.

Test critical boundaries: 49/50, 59/60, 84/85, 89/90, 98/99; money/debt failure boundaries; final week/month transitions; arrests before and after a checkpoint; interrupted saves; exhausted content pools; repeated failures; modified song references; and changed story decisions after reset.

Campaign testing needs a route matrix covering endings and consequential choices, plus representative content seeds. One completed playthrough validates one path, not the whole project. Claude review can help find errors and challenge assumptions, but does not constitute independent user testing or a benchmark unless actual evidence is recorded.

Candidate release checks include stable frame pacing under maximum supported stage load, no reproducible audio underruns under declared conditions, calibrated effect/transition timing, understandable controls, readable crowd feedback, and successful campaign completion across the declared route matrix. Numeric performance targets remain open.

## 10. Resource and production risks

| Risk | Severity | Mitigation or decision gate |
| --- | --- | --- |
| Flexible composer expands into commercial-DAW scope | High | Explicit feature boundary, progressive controls, composer proof before world expansion |
| Automatic music grading is opaque or exploitable | High | Audible measurable behaviours, explanations, multiple valid solutions, adversarial cases |
| Perfect-score final boss amplifies every timing defect | High | Tolerant completion checks, clear feedback, device tests, accurate score display |
| Four-week economy cannot support two-song preparation | High | Calendar and cash-flow model before balancing content |
| Snapshot restores current song data by accident | High | Versioned/contained projects, restore tests, atomic checkpoint replacement |
| Garment and morph workload exceeds capacity | High | Fitting proof, measured item cost, controlled ranges, explicit asset counts |
| AI/token-only production lacks predictable asset throughput | High | Gate-based scope, evidence-based estimates, persistent source assets and review records |
| Crime, dialogue, jobs, and romances dilute the core | Medium–high | Connected chapter slice, limited minigame breadth, cast and branch budgets |
| Genre palette feels superficial | Medium–high | Deliberate audio curation and genre-specific listening feedback |
| Sharing becomes an online-service project | Controlled by priority | Keep all sharing last; core remains offline-capable |

The response to a failed gate is to diagnose and propose a concrete revision. Binding creative decisions cannot be silently dropped; Brandon must reopen them if a necessary scope change conflicts with the register.

## 11. Source register

Checked 2026-12-14. These establish specific tool facts, not Type001 performance or commercial prospects. All architecture judgements and suitability recommendations above are inferences requiring validation.

- **S1:** [Godot official licence](https://godotengine.org/license/).
- **S2:** [AudioStreamGenerator, official stable documentation](https://docs.godotengine.org/en/stable/classes/class_audiostreamgenerator.html).
- **S3:** [Sync gameplay with audio, official stable documentation](https://docs.godotengine.org/en/stable/tutorials/audio/sync_with_audio.html).
- **S4:** [Available 3D formats, official stable documentation](https://docs.godotengine.org/en/stable/tutorials/assets_pipeline/importing_3d_scenes/available_formats.html).

Earlier comparator research identified crowd-responsive mixing and sharing in the official [FUSER announcement](https://news.xbox.com/en-us/2020/02/26/introducing-fuser-a-revolutionary-new-music-game-experience/) and game-like composition in [KORG Gadget](https://www.korg.com/us/products/software/korg_gadget_for_nintendo_switch/index.php). Type001's proposed integration may distinguish it, but originality, audience size, sales, and willingness to pay have not been validated.
