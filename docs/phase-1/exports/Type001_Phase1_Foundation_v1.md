# Type001 — Phase 1 Foundation

Final concept draft v1.0 · 2026-12-14 · Creative director: Brandon Burd

This document compiles the final Phase 1 concept, GDD, technical feasibility report, decision register, project scope, development roadmap and next-chat handoff. It is suitable for continued design and repository transfer. No production code has been written, no engine selected, and no gameplay/technical proof completed. Binding decisions, targets, proposals and open details are distinguished in the register.

Latest authority: raw 50 + live effects 20 + transitions 10; exact legend-checkpoint rollback including choices and campaign songs; separate cross-career mixer; sharing last; ordinary final boss requires 99.

## Contents
1. [Concept brief](#1-concept-brief)
2. [Game Design Document](#2-game-design-document)
3. [Technical feasibility report](#3-technical-feasibility-report)
4. [Decision register](#4-decision-register)
5. [Project scope](#5-project-scope)
6. [Development roadmap](#6-development-roadmap)
7. [Chat handoff](#7-chat-handoff)


## 1. Concept brief

Foundation draft v1.0 · 2026-12-14

#### The game

Type001 is a story-driven music-career RPG set in a strange cyberpunk/steampunk world with fantasy elements under development. The player is an emerging music artist building a career from street performances and local clubs toward arena appearances, major raves, and an original flagship festival.

Players compose actual tracks, prepare sets for particular audiences, perform with live effects and transitions, and challenge rival artists and career-defining legends. Outside the booth, they must earn money, eat, pay rent, develop relationships, and navigate a decaying world of ambition, crime, corruption, and occasional tragedy.

The central experience is: **create something of your own, make it connect with a room, and decide what you are willing to risk for the next opportunity.**

#### What the player does

- Build beats and full tracks with a hybrid editor: approachable starting material, editable musical patterns, arrangement tools, and flexible advanced controls.
- Acquire randomized musical content through packs bought with campaign currency. Tools and progression-critical gear follow a fixed career structure.
- Read event briefs, choose opportunities, prepare suitable tracks, and select clothing and equipment.
- Perform a set, use effects meaningfully, transition into another prepared track, and watch the crowd meter respond.
- Spend the four weeks of each in-game month on major activities, including song creation, a conventional job minigame, or fictional gang-related illegal income activity.
- Explore interactive 2.5D hubs, pursue relationships, face setbacks, and make story choices that determine endings.
- Recover from severe failure by returning to the exact save after the last legend victory, with the opportunity to choose differently.
- Use a separate mixer mode to create outside the campaign calendar using a collection drawn from sounds acquired across careers. Sharing is a final-priority extension.

#### Performance identity

| Component | Maximum |
| --- | ---: |
| Raw musical material and preparation | 50 |
| Live effects | 20 |
| Transitions into another suitable prepared track | 10 |
| Five suitable clothing pieces | 10 |
| Gear | 9 |
| **Player ceiling** | **99** |

Three scored gear slots are the current interpretation of the nine-point gear allowance; their exact count and names still require confirmation. The base targets are 50 for solo paid gigs, 60 for regular battles, 85 for legends, 90 for late professional events, and 99 for the ordinary final boss. Rare authored defeats can feature an opponent at 100 and advance the story.

These are game performance points. They do not claim to measure an objective universal quality of music or a literal percentage of audience members.

#### Tone and story

The intended tone combines bass-heavy spectacle, odd fantasy, crude humour, and sincere consequences. Persona 5 is a reference for character depth and calendar pressure; Dark Souls informs decay, danger, and the darker world, rather than physical combat. Tony Hawk's Underground and South Park are humour references, not templates to copy.

Brandon retains authorship of the narrative. Breakups, corruption, family loss, defeat, and violence are possible story material; none is a mandatory checklist. Specific characters, inciting incident, magic rules, plot branches, romance routes, and endings remain to be written. Music choices do not secretly select the ending.

#### Intended scale

The target is a 10–15-hour campaign excluding music creation, with exploration and interactions included. Total elapsed playtime will be longer and is not estimated. Whether performance time belongs inside the 10–15-hour target remains open.

PC is the intended release direction, with itch.io a possible destination. A 2.5D presentation is selected. Character customization targets include 20–30 hairstyles, ten faces for each of two character presentations, four body-adjustment areas, about ten starter clothing pieces, and roughly one hundred shop options. Those content counts are aspirations pending an asset-pipeline proof.

#### Why this combination may matter

Music-creation games and crowd-responsive mixing have precedents. Type001's intended distinction is the integration of player-owned composition with an authored personal career, living costs, relationships, and consequential choices. Originality and commercial demand have not been established through market testing.

#### Production position

The design has a coherent core. Its full scope remains conditional on proving the composer, synchronized performance, readable scoring, checkpoint restoration, and customization workflow. Resources currently consist of AI tools and tokens plus Brandon's direction and hands-on decisions. There is no fixed deadline, verified schedule, finished build, or guarantee that the complete content ambition can be delivered under that resource model.


## 2. Game Design Document

Foundation draft v1.0 · 2026-12-14

Status: integrated concept foundation. Binding decisions are identified in the decision register. Detailed balance, engine choice, asset production, and the authored story are unfinished. Recommendations below do not become binding simply by appearing in this document.

#### 1. Product vision

A music-career RPG where composition, performance, and life decisions support one another. Players make tracks they can recognize as their own, use them to connect with specific audiences, and pursue a precarious career through an original cyberpunk/steampunk world with fantasy possibilities.

The player fantasy is authorship and ascent: starting with limited money and musical material, developing an identity, meeting rivals and allies, and becoming capable of commanding major stages. Financial pressure and narrative consequences keep success from feeling automatic.

##### Design pillars

1. **Musical ownership:** meaningful control over audible results, with guidance that explains rather than silently replaces decisions.
2. **Readable performance:** preparation, live effects, transitions, clothing, and gear contribute under understandable rules.
3. **Consequential career:** time and money create tradeoffs; story choices shape relationships and endings.
4. **Creative constraints:** randomized sound content changes the material available without randomizing vital tools or blocking progression arbitrarily.
5. **Distinctive world:** technology, fantasy, humour, and decay share a coherent artistic direction.

##### Audience and platform

Target audience: players attracted to music creation, RPG progression, unconventional humour, and authored character stories. Novices and experienced music-makers are both intended, but one interface may not serve them equally well without progressive disclosure.

PC is the intended direction; exact operating systems, controls, minimum specifications, pricing, and distribution are open. itch.io is a possibility. Online multiplayer is not an approved feature.

#### 2. The recurring experience

##### Campaign loop

Inspect the calendar and finances → choose a major weekly activity → acquire or develop musical material → prepare for a suitable booking → explore and make story choices → perform or compete → receive money, reputation, and consequences → challenge a legend when eligible → establish the next checkpoint.

##### Performance loop

Read the event brief → prepare suitable tracks → rehearse the raw material and planned performance → equip clothes and gear → enter the stage → use effects and transitions at musical opportunities → receive a readable result.

##### Creative loop

Acquire a sound or pattern → audition it → combine it with owned material → edit notes and rhythm → arrange sections → refine the mix → use the result in a campaign set or standalone mixer project.

The loops must remain connected. An economy dominated by repetitive work would bury the music. A composer detached from consequences would weaken the career. High scores determined mostly by tags would undermine authorship.

#### 3. Setting and creative direction

The setting combines cyberpunk and steampunk directly. Fantasy elements are welcomed as a direction; wizard DJs are compatible with the emerging theme. No specific cosmology, species list, class system, or magic law has been approved.

**Candidate world rule:** structured sound can influence physical reality, with steam machinery providing power, digital systems providing control, and some performers shaping those effects through magic. This is a unifying proposal for Brandon to accept or replace.

Interactive hubs connect streets, housing, shops, work, social spaces, black-market contacts, and venues. Exact map, location count, traversal controls, and event geography remain open. The selected presentation is 2.5D; a seamless open world is not required.

The scene includes an original flagship festival and an original community ethos inspired by the social ideals of rave culture. Names and institutions should be created for Type001. No existing festival, franchise character, or protected musical recording is needed.

#### 4. Story and relationships

Brandon is the creative director and expects to author approximately 90% of the story verbatim. The project should support that writing through continuity checks, event state, pacing, production planning, and implementation tools.

The intended narrative has character depth, several paths, multiple endings, humour, crime, loss, and moments of genuine defeat. Possible material includes romantic breakups, family death, corrupt institutions, back-alley violence, and dangerous vendors. These are possibilities, not a requirement to include every tragedy.

Endings follow actual story choices. The music genre, pack draw, and composition score must not secretly choose an ending. A battle can create the circumstances for a scene, but any ending-changing choice should be authored and recorded as such.

Romance and relationship options include male and female characters. Exact player-character options, relationship availability, cast size, and route structure remain open. Do not invent a finished cast or plot and attribute it to Brandon.

**Proposed narrative structure:** a central career spine with selected branch points and relationship variations, allowing consequences while keeping scene production finite. Full independent campaigns for every romance or moral path are not approved.

Story failure and systemic failure are distinct. A bad ending resolves an authored path. A severe economic or criminal setback can trigger a checkpoint restoration. Rare scripted defeats advance the story rather than forcing endless retries.

#### 5. Four-week calendar

Each in-game month has four weeks. Creating a new campaign song consumes a week. Major activities can also include a conventional 9–5 job minigame or a week devoted to fictional gang-related illegal income activity.

The initial direction permits up to two battles per month. It remains open whether contenders and legend challenges share those slots, and whether solo paid gigs are outside that limit. The time charged for performances, relationships, exploration, shopping, rehearsing, and track revisions must be settled before balancing the economy.

**Proposed rule for evaluation:** one major weekly commitment, with exploration and booked stage appearances scheduled around it. This provides room for both work and career progress; it is not yet approved. A stage appearance must not consume an additional week unless the calendar explicitly accounts for it.

Illustrative month under that proposal:

| Week | Major commitment | Possible evening event |
| --- | --- | --- |
| 1 | Legal work | Exploration or a story scene |
| 2 | Create track A | Eligible solo gig, if scheduled |
| 3 | Create track B | One regular battle |
| 4 | Legal work or a risky income branch | One contender battle, if eligible |

This example is a calendar consistency sketch, not balanced content. Eligibility, travel, fees, living costs, and exact rewards are not assigned.

Two-track transitions make early timing important. The opening must supply a viable opportunity to create two tracks before the player is required to perform a full transition-based set. Starter funds, early targets, income options, and event timing must support this without giving unapproved free songs.

#### 6. Economy, work, and crime

The player pays rent and buys food. The initial failure conditions include starvation, inability to meet rent obligations, and debt above 1,000 units. The chapter-retry rule now replaces the original total-career loss. Currency, costs, grace periods, debt accounting, and exact triggers remain open.

Income sources include solo performances, competitive rewards, a conventional job minigame, and fictional drug-dealing activities linked to gangs. Criminal opportunities begin at street level and can expand with fame. Arrest, fines, jail, and extreme situations can force a chapter reset.

Illegal income is represented as an abstract fictional risk/reward activity with choices and consequences. Specific minigame actions and risk values are undefined; real-world distribution procedures are unnecessary to the design.

Black-market performance equipment weakens opponents rather than allowing the player to exceed the score cap. Detection, severity, affordability, and its precise relationship to legal victory targets remain open. The confirmed final-boss requirement of 99 must not be silently bypassed.

**Recommended economic constraint:** a legal route remains financially viable. Criminal income can offer a different risk profile without becoming the only route that makes the campaign solvable. This is a recommendation requiring later economic modelling.

The minimum model must track opening cash, weekly income, event fees, predictable living costs, purchases, debt, and recoverable versus chapter-ending penalties. No prices or income rates are yet approved.

#### 7. Hybrid music editor

##### Approved direction

An approachable hybrid editor with flexible, almost unrestricted creative control. Players create beats and complete songs. FL Studio and its content are removed from the project; Type001's musical tools and original library are to be developed independently.

Referenced styles include EDM, house, trap, techno, rock, and lo-fi. Seven or eight genre categories are a possible target, not a finalized taxonomy. Styles can overlap; a single sound may support several contexts.

##### Proposed editor foundation

- Tempo-based transport and a common musical timeline.
- Drum/pattern sequencing, editable note patterns, arrangement sections, and layered musical roles.
- Instrument presets and original sound material separated from note sequences and chord progressions.
- Level, pan, supported effects, and clear controls for arranging changes over time.
- Explained assistance for supported tempo, harmony, phrasing, and mix issues.
- Advanced editing that can release assistive constraints.
- Auditioning, favourites, undo/redo, and recoverable project persistence.

These are a proposed feature boundary. External plugins, microphone recording, arbitrary audio imports, and full commercial-DAW parity are not approved.

##### Musical compatibility

Tempo alignment alone cannot guarantee musical compatibility. Supported material must be curated for usable tempo ranges, phrasing, harmonic context, role, and mixing behaviour. Assistance should be honest about its limits and should not treat deliberate distortion, repetition, or dissonance as universally wrong.

The ambition is hundreds of thousands of meaningful combinations. This is not a requirement for hundreds of thousands of separately authored samples. The number of distinct source assets remains open. Combinatorial counts do not prove musical quality.

##### Campaign project cost

A newly created campaign song belongs to a paid week of campaign time. Editing/revision costs and the boundary between revising a song and creating a second one remain open. The player cannot bypass the week rule simply by relabelling an entirely different composition as an edit.

#### 8. Randomized musical packs

Randomization mainly affects musical content. Progression-critical tools, equipment access, and core career rules remain dependable.

| Pack | Direction | Status |
| --- | --- | --- |
| General musical pack | Five random sounds or progressions across eligible styles | Selected concept; exact distribution open |
| Genre-focused pack | Higher price for five items from a chosen style, such as EDM or rock | Selected concept; role targeting is a proposal |
| Drum pack | Separate and cheaper than major musical packs | Selected concept; contents and price open |
| Arena-level pack | Ten items | Higher-tier target |
| Highest-level pack | Fifteen items | Higher-tier target |

Original synthesis presets, authored musical patterns, and original sound recordings are possible content sources. No sample library is assumed to be available. Rock requires purposeful instrumentation and writing rather than a generic synth palette relabelled as rock.

**Proposed protections:** avoid exact duplicates while unseen eligible material remains; preserve deterministic pack draws when restoring the same campaign state; explain the eligible pool; keep a useful spread of roles. The finite-pool exhaustion rule, catalogue scale, and randomness implementation remain open.

Genre packs narrow the draw without specifying every item. Larger packs expand the available vocabulary; they do not add extra score above the approved caps. There is no proposed real-money pack store.

#### 9. Equipment, wardrobe, and event briefs

Gear access follows legend progression. An event may require a functional slot while accepting several qualifying items. A larger collection provides alternative creative approaches.

Three scored gear slots are the working interpretation of the nine-point allowance, with three points per qualifying slot. Exact slot count and categories still require confirmation. Five suitable clothing pieces contribute two points each. Candidate wardrobe slots are torso, legs, footwear, headwear/eyewear, and an accessory; these names are not approved.

Clothes have price, appearance, rarity, and scene affinities. The initial direction includes plain low-cost pieces without bonuses and rare coordinated outfits useful to several styles. Rarity can improve flexibility or appearance while preserving the two-point-per-piece ceiling.

**Proposed booking generation:** preserve venue identity and rank difficulty, choose an event brief with reachable alternatives among owned or realistically affordable shop content, then freeze it when posted. Optional aspirational bookings can remain inaccessible while at least one career route is viable.

Visible shop availability is insufficient if the player cannot afford an item before the event. Essential expenses and time must be included in that reachability check.

#### 10. Performance and battles

##### Event types

| Type | Role | Base target |
| --- | --- | ---: |
| Solo paid gig | Earn income and career standing | 50 |
| Regular battle | Compete for a crowd | 60 |
| Contender event | Qualify for a legend | Target and calendar category open |
| Legend battle | Career progression and checkpoint | 85 |
| Late professional event | Demonstrate advanced performance | 90 |
| Ordinary final boss | Final career challenge | 99 |
| Rare authored defeat | Story event with an opponent at 100 | Player cannot win through normal score |

For ordinary events, meeting the displayed target is the proposed success comparison. The final boss is explicitly won only at 99. Targets are selected design values, not playtested difficulty.

##### Score budget

Let R be raw score, E live effects, X transitions, C clothing, and G gear:

**S = R + E + X + C + G**, with maxima **50 + 20 + 10 + 10 + 9 = 99**.

The former assistant breakdown of the musical 80 into 30/25/15/10 is superseded. The earlier suggestion that passive playback could automatically obtain the entire 80 is also superseded by the new live-performance requirements.

##### Raw score: 0–50

Evaluates suitable prepared musical material against the event's brief. Detailed subweights are open. Proposed dimensions include audibly relevant musical roles, groove, phrasing, arrangement, and technically coherent playback. These are supported game criteria rather than universal judgements of artistic worth.

When two tracks are used, both must satisfy the event's required raw parameters. Raw score remains capped at 50 across the set; adding tracks must not multiply it. The exact aggregation method is open. A time-weighted or checkpoint-based evaluation of audible material is a candidate.

##### Live effects: 0–20

Effects added during performance contribute up to twenty points. They must affect audible music and suit the event context. Merely equipping a device or leaving a hidden effect active should not automatically count as full live performance.

The initial supported effects, controls, timing windows, acceptable parameter ranges, and scoring rubric are open. Proposed controls use broad musical opportunities and quantized activation where useful, rather than assuming a mandatory twitch rhythm game. Assistance and accessibility behaviour need explicit approval.

##### Track transitions: 0–10

The player transitions into another prepared track under the same event requirements. Proposed evaluation considers phrase placement, compatible tempo/harmonic context, level continuity, and the intended musical handoff. Exact checks and weighting remain open.

An empty second project, an inaudible track, or a file renamed to mimic a second track must not earn full transition points. Whether near-identical remixes count as separate prepared tracks needs specification.

##### Stage flow

Read brief → prepare tracks and loadout → rehearse → lightning introduces the meter → rival exchange and player performance → effects and transitions influence crowd reaction → final result explains score and rewards.

The battle meter moves with crowd response. Solo gigs use a filling response meter. Its displayed motion must reconcile with the final score, rather than introduce random losses after a qualifying performance. Opponents need audible musical identities; exact exchange structure and presentation length are open.

##### Arithmetic consequences

- Perfect raw music plus all clothing and gear reaches 69 without live effects or transitions.
- A legend at 85 requires at least 16 live points in that best-case preparation scenario.
- Without effects, the maximum is 79; legend success therefore requires effects.
- Without transitions, the maximum is 89; professional events at 90 require transition points.
- The final boss requires all 50 raw, all 20 effects, all 10 transitions, all 10 clothing, and all 9 gear points.

These constraints create a natural learning progression but do not prove good balance. A perfect-score finale requires transparent, achievable conditions with several valid musical approaches, tolerance for ordinary device latency, and accurate score display.

##### Authored defeats

Rare scripted opponents can reach 100 while the player cannot exceed 99. These events should clearly resolve into subsequent story, rather than offer endless futile retries or silently pretend to be ordinary winnable bookings. Their economic and narrative consequences remain to be authored.

#### 11. Career progression

The broad ascent is streets/local clubs → bars and larger venues → small arenas → major stages and raves → the flagship festival/final challenge. These are career directions, not an approved exact rank list.

Street Legend, Bar Legend, and Small Arena Legend are early examples. Exact names, count, qualification rules, unlock catalogue, and chapter duration remain open. Legend victories expand gear access and establish checkpoints.

Charm, Dominance, and Courage remain possible progression attributes or trees. No specific tree has been approved. They must have distinct functions and cannot silently increase the player's total beyond 99.

#### 12. Failure and exact checkpoints

After each legend victory, save a complete campaign snapshot. A new-career opening snapshot is a necessary proposed fallback before the first legend.

On a chapter reset, restore that exact campaign point: calendar, money, debt, food state, inventory, gear access, pack draw state, event progress, relationships, story flags, choices, NPC outcomes, and campaign song projects. Anything acquired or created after the checkpoint is lost from the campaign. Choices made since then can be changed on replay.

There is no persistent locked-choice journal. The earlier retained-choice/reapplied-consequence proposal is explicitly rejected by the latest instruction.

Ordinary convenience saves, recovery after a crash, and voluntary save/load rules remain open. They must not accidentally replace the designated legend fallback or undermine the chapter-failure rule.

#### 13. Separate mixer mode

Mixer mode lets players create music outside campaign time and progression. Its sound collection spans material acquired across careers. This persistent collection is distinct from the current campaign state.

Working interpretation: add sound/pattern identifiers when legitimately acquired, including those later lost from a campaign through reset. Whether merely seeing shop content qualifies is open. Mixer-created projects persist within mixer mode. Campaign songs are not automatically preserved or copied there after failure.

**Proposed isolation rule:** mixer projects and its broader collection cannot be imported into a campaign to bypass weekly creation costs or unlocks. This follows the campaign constraints but needs explicit confirmation before implementation.

Sharing is the very last priority. No hosted feed, account service, multiplayer, or sharing infrastructure is required for the core. Local export and exchange formats can be evaluated late without committing to a hosted platform.

#### 14. 2.5D presentation and customization

Selected foundation: 2.5D. Candidate pipeline: painted/layered locations with controlled cameras and stylized real-time 3D actors, shared between exploration, performances, and wardrobe previews. A sprite-based alternative remains available if it better meets the visual requirements; the exact pipeline is not approved.

Customization targets: 20–30 hairstyles; ten faces for each of two character presentations; adjustments for chest, stomach, legs, and hips/rear; about ten starter clothing pieces; roughly one hundred store options. Separate authored garment shapes from material variants when counting work.

A common skeleton and controlled morph ranges can reduce duplication, but clothes still need matching deformation, layering rules, animation checks, and tests at supported extremes. Hair and accessories also require compatibility work. Character geometry does not earn additional score.

The sound and interface identity should support bass-heavy performance, readable crowd feedback, and the fantasy/industrial mixture. Lightning and stage spectacle should remain understandable and offer intensity settings. Exact controls, UI style, art bible, and animation budget are open.

#### 15. Campaign length and replay

Target: 10–15 hours excluding music creation, including walking, interactions, and story. Whether stage performance time is included remains open. Total player time also depends on composition habits, retries, and optional work; no total-time promise is made.

Replay comes from different sound acquisitions, changed story choices, relationships, economic approaches, performance strategies, and endings. Randomizing the entire story or progression-tool structure is not required. Exact checkpoints allow a player to revisit decisions without restarting the entire career.

#### 16. Completion criteria for the foundation

This document supplies an integrated concept and identifies consequential unknowns. Before production scope is locked, define the first playable month, score rubrics, calendar costs, first two-track learning sequence, initial economy, checkpoint schema, fantasy rules, core cast, and asset workflow. Technical proof gates and the release acceptance plan are specified in the companion reports.


## 3. Technical feasibility report

Foundation draft v1.0 · 2026-12-14

#### 1. Assessment

**The core is technically plausible, with several high-risk systems still unproven.** Calendar progression, authored dialogue, fixed gear unlocks, and complete checkpoint snapshots are conventional software problems. A flexible musical editor, synchronized live effects and two-track transitions, believable automatic scoring, and adjustable characters with a substantial wardrobe require focused evidence before committing to the full campaign.

No engine, language, plugin, audio framework, or art pipeline has been approved. No playable prototype, audio benchmark, save/load test, asset fitting test, route test, or user study has been performed. The score arithmetic and document consistency are the only checks completed during Phase 1.

Resources are AI tools and tokens plus Brandon's creative direction and eventual hands-on acceptance. Claude is intended to review progress through GitHub. This resource statement is not a costed staffing plan or proof of throughput. No paid asset, contractor, or hosted-service budget is committed, and no reliable delivery date can be stated.

#### 2. Engine evaluation candidate

**Proposal: evaluate Godot first, without selecting it yet.** Its official licence permits commercial use under MIT terms, with notices required when distributing the engine. [S1]

Official documentation describes runtime audio generation, but cautions that this generator is better suited to C# or compiled extensions for performance. [S2] Its synchronization guide discusses buffered playback and output latency. [S3] Its asset documentation describes glTF scene import. [S4]

These facts support a small evaluation, not a claim that Godot already solves Type001. The inference that it may suit an AI-assisted, low-cash 2.5D project comes from the proposed requirements. The audio and art proof gates must settle the choice. No current engine release number is pinned; the stable documentation alias can change, and the synchronization guide displays a version-update caveat. Verify APIs against the exact version used in the later evaluation.

If the candidate fails, identify whether the bottleneck is the audio design, implementation language, content, or engine before changing foundations. Do not reopen the approved game direction merely to accommodate an untested tool preference.

#### 3. Proposed architecture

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

#### 4. Audio strategy

##### Musical representation

Store musical intent as editable patterns, note events, instruments, sections, effect plans, and references to original audio where needed. Separating pattern data from timbre increases useful combinations without requiring a separate rendered file for every result.

Use one transport for both prepared tracks. Schedule phrase changes and transitions against it. UI indicators should use the audible playback position, with latency accounted for, rather than assuming that pressing play immediately produces sound.

##### Sound creation

The original palette can combine authored synthesis presets, drum design, editable musical progressions, and original recordings when justified. The exact synthesis methods and content quantity remain open. Instrument authenticity, especially for rock, is an audio-content problem that cannot be solved by changing a genre label.

Do not implement every oscillator, sampler, resampler, effect, file format, and streaming component from first principles merely because FL Studio was removed. The approved requirement is independence from FL Studio and development of Type001's own music feature and original content. Any external component still needs a suitability and licence check before adoption.

##### Effects and transitions

Start evaluation with a small proposed subset of effects that serve different musical purposes. The final list is open. An effect must be audible and contextually relevant to earn contribution. Avoid making effect repetition or maximum intensity an automatic scoring strategy.

The two-track path needs simultaneous audio availability, level control, phrase alignment, suitable supported tempo ranges, and dependable transitions. Preload essential material before a performance; avoid loading a new instrument synchronously at a critical handoff.

Near-unrestricted editing increases the supported input space. State explicit limits for tempo range, polyphony, layers, track duration, supported transformation quality, and automation density after measuring a proof. No limits are approved yet, and no promise of universal musical compatibility is justified.

#### 5. Scoring feasibility

Approved budget: raw 50, live effects 20, transitions 10, clothing 10, gear 9, total 99. Exact subchecks are still open.

Automatic assessment can credibly evaluate defined behaviours in Type001's own editor: use of a requested musical role, audible activity, phrase changes, transition completion, supported musical alignment, and technical delivery. It cannot credibly claim to determine universal artistic greatness.

The raw material in both tracks must meet the event context, while raw contribution remains capped at 50 across the set. Choose an aggregation method that prevents a very short compliant section from masking an unsuitable performance.

Effects and transition events need timestamps and relevant parameters so results can be reproduced and explained. Clothing and gear checks should remain distinct from sound analysis. Make all contributions sum to the displayed total exactly.

**Final-boss risk:** only a perfect 99 wins. Define completion conditions with achievable tolerance bands and several valid solutions, not hidden floating-point precision or subjective preferences. An implementation that displays 99 but rejects the player because its internal number is 98.999 is unacceptable. Exact scoring representation, rounding, and comparison rules must be specified before coding this rule.

**Sabotage risk:** opponent debuffs and fixed event thresholds are not yet reconciled. Final 99 and rare scripted opponent-100 events must not be silently bypassed. Define a formal opponent/target model before implementing black-market modifiers.

#### 6. Exact checkpoint design

The latest instruction removes the complicated retained-choice system. Capture the complete campaign after each legend, including campaign project versions and random-generation state. Reset replaces the current campaign with that snapshot. Later choices can change.

Critical engineering recommendation: mutable song files must not overwrite the versions referenced by a checkpoint. Use snapshot-contained project data or immutable/versioned project objects with a manifest. Restoring an old money value while loading the newest version of a song would violate the approved rule.

Proposed save contents: schema version, content-catalogue version, career ID, calendar, economic values, inventory, fixed gear unlock state, pack seed/cursor, events, qualification progress, story/relationship flags, NPC outcomes, appearance/loadout, and campaign project references. The exact schema remains open.

Write a new checkpoint completely and validate it before promoting it to the active fallback. Keep a recoverable previous valid copy. Crash recovery should not partially replace a legend checkpoint. These are reliability recommendations for later implementation.

Separate profile state includes mixer projects and the persistent cross-career sound collection. The current interpretation is sounds actually acquired, even if later lost from the campaign. Catalogue entries need stable identity or a durable generation recipe so those sounds remain reproducible after a campaign rollback.

#### 7. 2.5D and asset workflow

2.5D is selected; the exact actor pipeline is not. Candidate: layered environments with controlled cameras and stylized 3D actors. Shared rigs and authored garment cuts can reduce duplicated facing and animation work while retaining body adjustments.

Key asset proof: a representative body, the proposed morph ranges, several incompatible-looking garment cuts, hair/accessories, exploration motion, and stage animation. Clothing needs matching deformation and coverage rules; a common skeleton alone does not make it fit.

There is no existing verified model, wardrobe, animation library, or production art pipeline. AI-generated concepts do not establish availability of compatible final 3D assets. Define how editable assets are created, reviewed, and reproduced before approving the original customization counts.

#### 8. Proposed proof gates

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

#### 9. Quality assurance plan

Use focused automated tests for arithmetic, calendar transactions, pack determinism, checkpoint identity, story conditions, and score-cap invariants. Use hands-on listening and target-player feedback for musical quality, guidance, perceived fairness, and engagement.

Test critical boundaries: 49/50, 59/60, 84/85, 89/90, 98/99; money/debt failure boundaries; final week/month transitions; arrests before and after a checkpoint; interrupted saves; exhausted content pools; repeated failures; modified song references; and changed story decisions after reset.

Campaign testing needs a route matrix covering endings and consequential choices, plus representative content seeds. One completed playthrough validates one path, not the whole project. Claude review can help find errors and challenge assumptions, but does not constitute independent user testing or a benchmark unless actual evidence is recorded.

Candidate release checks include stable frame pacing under maximum supported stage load, no reproducible audio underruns under declared conditions, calibrated effect/transition timing, understandable controls, readable crowd feedback, and successful campaign completion across the declared route matrix. Numeric performance targets remain open.

#### 10. Resource and production risks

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

#### 11. Source register

Checked 2026-12-14. These establish specific tool facts, not Type001 performance or commercial prospects. All architecture judgements and suitability recommendations above are inferences requiring validation.

- **S1:** [Godot official licence](https://godotengine.org/license/).
- **S2:** [AudioStreamGenerator, official stable documentation](https://docs.godotengine.org/en/stable/classes/class_audiostreamgenerator.html).
- **S3:** [Sync gameplay with audio, official stable documentation](https://docs.godotengine.org/en/stable/tutorials/audio/sync_with_audio.html).
- **S4:** [Available 3D formats, official stable documentation](https://docs.godotengine.org/en/stable/tutorials/assets_pipeline/importing_3d_scenes/available_formats.html).

Earlier comparator research identified crowd-responsive mixing and sharing in the official [FUSER announcement](https://news.xbox.com/en-us/2020/02/26/introducing-fuser-a-revolutionary-new-music-game-experience/) and game-like composition in [KORG Gadget](https://www.korg.com/us/products/software/korg_gadget_for_nintendo_switch/index.php). Type001's proposed integration may distinguish it, but originality, audience size, sales, and willingness to pay have not been validated.


## 4. Decision register

Foundation draft v1.0 · 2026-12-14

Authority: Brandon's latest explicit instruction overrides older discussion. B = binding; T = target; P = assistant proposal; O = open; S = superseded. Approval applies to the selected decision, not every implementation detail an assistant subsequently suggests.

#### 1. Binding process

| ID | Decision | Status |
| --- | --- | --- |
| C-001 | Establish a coherent, original, technically feasible foundation; no production coding during this Phase 1 task | B |
| C-002 | Explicitly approved decisions bind later work unless Brandon reopens them | B |
| C-003 | Apply counterarguments and successive critical refinements to significant proposals | B |
| C-004 | Never fabricate research, capabilities, tests, estimates, or evidence | B |
| C-005 | Maintain decisions and open questions; deliver GDD, feasibility, scope, register and roadmap | B |
| C-006 | Conclude this brainstorming session with a final draft suitable for continued work in another chat | B — latest request |

#### 2. Selected game direction

| ID | Decision | Status / boundary |
| --- | --- | --- |
| D-001 | Hybrid music creator with flexible, almost unrestricted creative control | B; exact editor limits are open |
| D-002 | Randomization mainly affects musical content, not progression-critical tools; gear access follows fixed legend progression | B |
| D-003 | General five-item musical packs, costlier genre-focused packs, cheaper separate drums, and larger higher-tier packs | B concept; 10/15 item tiers and exact genre count remain content targets |
| D-004 | Chapter retry from a legend checkpoint | B principle; its former retained-choice semantics are superseded by D-015 |
| D-005 | Actual story choices determine endings rather than musical genre/score | B |
| D-006 | 2.5D presentation | B direction; sprite/3D-actor pipeline not selected |
| D-007 | FL Studio is removed; develop Type001's original music feature and content | B; no new general-purpose engine requirement implied |
| D-008 | Music caps at 80, clothing at 10 through five pieces, player total at 99, suitable gear at 3 per scored slot | B; three gear slots are an inference from the nine-point remainder |
| D-009 | Solo target 50; regular battle 60; legend 85; late professional performance 90; ordinary final boss requires 99 | B; detailed rubrics and comparison/display conventions remain open |
| D-010 | Rare scripted opponent-100 defeats can occur | B concept; narrative flow and resource consequences need authoring |
| D-011 | Black-market equipment cuts opponent stats rather than increasing the player's maximum | B; precise interaction with fixed targets is open |
| D-012 | Dark world can include crime, decay, breakups, defeat, family loss and violence | B tonal permission; individual tragedies are optional story material |
| D-013 | No fixed deadline | B; one/two years is an aspiration, not a schedule |
| D-014 | Musical 80 splits into raw 50, effects added during performance 20, and transitions into another suitable prepared track 10 | B — latest instruction; replaces every earlier musical suballocation |
| D-015 | Restore the entire campaign to the exact save after the last legend; post-checkpoint choices and songs are lost and choices can change on replay | B — latest instruction; supersedes retained-choice journal and retained campaign-song proposals |
| D-016 | Separate mixer mode creates outside campaign time using a sound collection spanning playthroughs | B direction; exact collection membership and unlock timing open |
| D-017 | Sharing is not a focus and belongs at the very last priority | B; no hosted service is approved |
| D-018 | Four-week months; campaign song creation occupies a week; weekly activity options include a 9–5 job minigame and fictional drug dealing for street gangs | B direction; other activity time costs open |
| D-019 | Crime can scale with fame; capture, jail and extreme outcomes can force chapter reset | B concept; minigames, probabilities and thresholds open |
| D-020 | AI tools/tokens are the stated production resources; Claude is intended to review through GitHub | Current resource baseline; no actual integration, budget or throughput claim |
| D-021 | Retain the rising music-star career, crowd competition and legend progression as the selected concept foundation | B concept, confirmed by request to compile the established idea; exact rank list open |

#### 3. Targets and creative preferences

| ID | Target | Boundary |
| --- | --- | --- |
| T-001 | Cyberpunk/steampunk world with fantasy possibilities; wizard DJs fit the desired direction | Fantasy is welcomed; exact prevalence and rules are not approved |
| T-002 | 10–15-hour campaign excluding music creation, including exploration and interactions | Inclusion of performances and work minigames is unresolved |
| T-003 | PC release, possibly itch.io | Exact OS, distribution, pricing and storefront remain open |
| T-004 | 20–30 hairstyles; ten faces for each of two character presentations; chest, stomach, leg and hip/rear adjustments | Asset targets, not a validated production count |
| T-005 | About ten starter clothing pieces and roughly 100 shop options | Distinguish authored garments, variants and listings |
| T-006 | EDM, house, trap, techno, rock and lo-fi; perhaps seven/eight style categories | Final taxonomy and launch coverage open |
| T-007 | Large musical combination space, potentially hundreds of thousands of options | No requirement for that many individual source samples; no compatibility/quality proof |
| T-008 | Persona 5 character/story depth; Dark Souls-style darkness; irreverent humour referencing Tony Hawk's Underground and South Park | Qualities to interpret, not a commitment to those works' scale or content |
| T-009 | Original flagship rave/festival and community ethos | Names, values and institutions to be authored |
| T-010 | Brandon writes approximately 90% of the story verbatim | Respect creative authorship; exact writing plan open |
| T-011 | Up to two battles per in-game month | Initial direction retained; contenders, legends and solo-gig counting need definition |
| T-012 | Rent, food and debt pressure, including debt above 1,000 as an initial failure threshold | Current concept target; exact costs, grace periods and accounting unbalanced |
| T-013 | Male/female character options and relationship paths | Exact cast, availability and route topology open |

#### 4. Recommended implementation candidates — not approved

| ID | Candidate | Reason / remaining objection |
| --- | --- | --- |
| P-001 | Use event-relative, inspectable musical criteria | Avoid pretending to rank all musical art; can still become a tag puzzle |
| P-002 | Functional gear requirements with alternative valid devices | Supports personalization; devices still need distinct value |
| P-003 | Freeze a reachable event brief when posted, preserving venue identity | Avoids changing requirements mid-preparation; excessive tailoring can erase challenge |
| P-004 | Separate instrument timbre from editable pattern/progression data | Increases useful combinations; requires coherent editor design |
| P-005 | Seeded pack draws and exact-duplicate protection | Avoids reset rerolls and wasted rewards; finite-pool rule still required |
| P-006 | Persistent mixer collection tracks actually acquired sounds, including sounds later lost from campaign | Fits cross-career creativity; membership was not specified this precisely |
| P-007 | Do not import mixer projects/content into campaign | Protects weekly cost and campaign unlocks; exact boundary needs approval |
| P-008 | Layered environments with stylized 3D actors, shared rig and controlled garment/morph workflow | Preserves customization; fitting workload remains significant |
| P-009 | Musical magic as a unifying world rule | Connects fantasy and technology; exact lore remains Brandon's |
| P-010 | Evaluate Godot first, with no engine selected until audio/art proof | Low-cash candidate; timing and renderer suitability unproven |
| P-011 | One major weekly commitment plus scheduled side events | Resolves time pressure candidate; has not been approved |
| P-012 | Start-of-career fallback checkpoint and robust checkpoint versioning | Necessary engineering fallback; exact save policy open |
| P-013 | Maintain at least one financially viable legal route | Avoids making crime mandatory; economy must validate it |

#### 5. Open decisions

| ID | Question | Required before |
| --- | --- | --- |
| O-001 | Exact raw/effect/transition scoring rubrics, aggregation across two tracks, attainable perfect-score checks and comparison rules | Battle proof |
| O-002 | Three scored gear slots and exact slot categories; five wardrobe category names | Loadout implementation |
| O-003 | Opponent-debuff relationship to base targets without bypassing final 99 or authored defeats | Black-market performance system |
| O-004 | Costs in weeks for revisions, gigs, battles, jobs, crime, relationships, travel and exploration; monthly event counting | Economy and calendar scope |
| O-005 | First two-track learning sequence, initial money, early survival runway and starting sounds | First playable month |
| O-006 | Rent/food prices, debt rules, work payouts, arrest penalties and reset triggers | Balance model |
| O-007 | Exact genre catalogue, sound quantities, pack contents/prices and exhausted-pool behaviour | Audio content production |
| O-008 | Mixer collection membership and whether any campaign-to-mixer copying is explicitly permitted | Profile persistence |
| O-009 | World/magic rules, inciting incident, main cast, romance routes, rank count and endings | Narrative production |
| O-010 | Actor pipeline, body adjustment ranges, final art quantities and camera coverage | Asset production |
| O-011 | Engine/version, audio implementation language, supported hardware, OS and controls | Technical production |
| O-012 | Weekly human availability, token budget, actual review workflow and asset-production capacity | Reliable schedule |
| O-013 | What the 10–15-hour non-composition target includes; expected track/gig/battle lengths | Content budget |
| O-014 | Normal saves, crash recovery, voluntary reloads and pre-first-legend checkpoint behaviour | Persistence implementation |
| O-015 | Sharing/export format, rights language and delivery method | Last-priority extension only |

Open items are not a request to restart brainstorming now. They are the next conversation's specification backlog. Do not invent answers and label them approved.

#### 6. Explicitly superseded

| Old idea | Replacement |
| --- | --- |
| Permanent total-career game over | Exact chapter fallback at the last legend |
| Preserve story choices across a reset through a locked journal | Restore checkpoint choices; later decisions can change |
| Preserve failed-chapter campaign songs automatically | Campaign projects restore exactly; separate mixer has its own projects |
| Randomized critical tools or gear | Random musical content; fixed progression access |
| Musical 80 divided as 30/25/15/10 | Raw 50 + live effects 20 + transitions 10 |
| Passively playing a prepared song can automatically supply all musical points | Full 80 requires effects and transitions under the latest structure |
| Final boss at 98, or ordinary 99 can randomly lose | Only 99 wins the ordinary final boss |
| Integrate FL Studio or its library | FL Studio removed |
| Sharing as a major launch focus | Sharing at the very last priority |

#### 7. Refinement trail

The first concept combined a flexible studio, survival career, large content library, and branching RPG. Critical review exposed compatibility assumptions, gear-dominated scoring, potentially unwinnable random tools, and tension between long story and full-run failure.

Round 2 narrowed randomization to musical content, selected 2.5D, introduced chapter retries, and established an 80/10/9 score budget. A staged performance with optional live intervention was proposed and welcomed. The final-boss ambiguity was directly resolved to 99.

The final interview made live performance concrete through 50/20/10, replaced retained-choice restoration with an exact snapshot, introduced a separate cross-career mixer, placed sharing last, and clarified weekly jobs/crime. These changes override earlier ideas and form this handoff's current authority.


## 5. Project scope

Foundation draft v1.0 · 2026-12-14

#### 1. Scope position

This scope distinguishes the established game foundation from content ambitions and recommended proof boundaries. It does not silently cut approved mechanics. The full release is not yet estimated because musical tooling, art throughput, story size, and human availability are unmeasured.

The resource baseline is AI tools and tokens, with Brandon directing and writing the story and Claude intended to review through GitHub. No contractor, paid asset, hosted-service, or external QA budget is committed. Existing hardware and software availability must be checked before implementation, rather than assumed from this document.

#### 2. Core game foundation

| Area | Included direction | Definition still required |
| --- | --- | --- |
| Campaign | Rising music-star story, career ranks, crowd competition, legends, multiple story-choice endings | Actual plot, rank count, cast, route topology and scene budget |
| Creation | Hybrid beat/song editor with flexible advanced control and guidance | Supported layers, instruments, duration, editing limits and UI |
| Performance | Raw 50, live effects 20, transitions 10, lightning-introduced crowd meter | Musical rubrics, effect set, transition controls, exchange format |
| Preparation | Five clothing contributions, nine gear points, functional alternatives | Three inferred gear slots, exact wardrobe categories and affinity rules |
| Progression | Fixed equipment access through legends; randomized sound/progression/drum packs | Catalogue, quantities, unlock table and prices |
| Time | Four-week months, week-long song creation, work and fictional crime activities | Other time charges and monthly event-slot definitions |
| Survival | Rent, food, debt, fines, capture/jail and extreme reset outcomes | Cash-flow model and failure thresholds |
| Exploration | Interactive 2.5D hubs and story/social interactions | Location count, navigation and art workflow |
| Customization | Character options, body adjustments, hairstyles/faces/clothes | Asset-production proof and final counts |
| Persistence | Exact legend snapshots restoring all campaign state and projects | Recovery saves, snapshot schema and opening fallback |
| Mixer | Separate creation mode with a cross-career musical collection | Membership, project isolation and availability |

No physical combat is part of the core. Violence can exist in narrative events without adding a separate combat system.

#### 3. Content ambitions to budget

| Category | Current target or example | Budget status |
| --- | --- | --- |
| Non-composition campaign | 10–15 hours | Inclusion of performances/work minigames open |
| Styles | EDM, house, trap, techno, rock, lo-fi; perhaps 7–8 categories | Final taxonomy and coverage open |
| Musical possibilities | Hundreds of thousands of useful combinations | Source asset count and quality unproven |
| Pack sizes | 5, with 10/15 at higher tiers | Catalogue and draw rules must support them |
| Hairstyles | 20–30 | Aspiration pending pipeline proof |
| Faces | Ten for each of two character presentations | Aspiration pending pipeline proof |
| Body adjustments | Chest, stomach, legs, hips/rear | Controlled ranges and fitting workflow required |
| Clothing | About ten starter pieces plus roughly 100 shop options | Authored cuts and variants must be counted separately |
| Relationships | Male/female romance and social paths | Cast, route count and scene quantity open |
| Career milestones | Street/bar/small-arena examples progressing toward professional raves | Exact legend and venue counts open |
| Story paths/endings | Multiple | Names, count and branch coverage open |

The next content budget should give each location, character, legend, event, garment, instrument family, sound/pattern group, scene and ending a named entry. Estimate effort only after representative production work is measured.

#### 4. Recommended smallest connected proof

This is a prototype boundary, not a proposed reduction of the final game:

- One small hub, one work minigame, and one optional abstract crime interaction.
- A four-week calendar, living costs, a shop, and a small useful musical collection.
- Creation of two campaign tracks with a deliberately small editor.
- A solo gig, regular battle, and one legend challenge.
- One meaningful story choice, a short consequence, and a retry that allows the choice to change.
- A representative avatar and a few garments across the chosen body-adjustment ranges.
- Exact checkpoint restoration, including removal of later campaign song versions.
- A minimal separate mixer path proving persistent profile content cannot leak into campaign state.

The proof must demonstrate the connected experience. Several disconnected impressive screens would not establish the game's feasibility.

#### 5. Priority order

| Priority | Work |
| --- | --- |
| 1 | Settle score/calendar details and prove musical creation, timing, live effects and transition control |
| 2 | Prove scoring, economic flow, exact saves and campaign/mixer separation |
| 3 | Prove the 2.5D actor/wardrobe workflow and deliver a connected chapter slice |
| 4 | Expand the authored campaign, relationships, ranks, genres and content catalogue |
| 5 | Complete standalone mixer usability and cross-career collection behaviour |
| 6 | Balance, accessibility, polish, compatibility, route coverage and release validation |
| **Last** | **Any track sharing or export/exchange extension chosen for sharing** |

Mixer architecture can be considered early to prevent save incompatibility; a polished standalone mixer does not need to delay proof of the campaign. Sharing must not become a hidden dependency of offline creation or progression.

#### 6. Outside the current commitment

- Full commercial-DAW parity, arbitrary plugin hosting, and an unspecified professional recording suite.
- Online multiplayer, a hosted music feed, social accounts, online rankings, or ongoing service operation.
- A seamless open world, physical combat, or a separate wizard-combat/class system.
- An unlimited species/body catalogue, unrestricted garment layering, or unbounded morph ranges.
- A real-money pack economy.
- Full voice acting, motion capture, and cinematic quantities not supported by a content budget.
- A guaranteed completion date, guaranteed commercial outcome, or assertion that AI reviews replace gameplay testing.

These are not prohibitions on future discussion. They require an explicit scope decision rather than being inferred from broad creative freedom.

#### 7. Change control

Any proposed change must identify the affected binding decisions, benefit, implementation burden, asset burden, test burden, and alternatives. Implementation details can be decided normally when they respect the approved direction. Conflicts with binding decisions must be brought to Brandon rather than silently resolved by cutting the feature.

#### 8. Release readiness

Release requires a complete intended campaign route matrix, correct ending conditions, reliable exact resets, functional live performance and scoring, stable sound playback under declared supported conditions, a usable composer, finished core content, and transparent controls/results. Brandon's start-to-finish acceptance is essential. Broader route, seed, hardware and player feedback still need coverage.

The project is ready to leave this brainstorming session with a foundation draft. It is not yet ready for a fixed-price/fixed-date production commitment.


## 6. Development roadmap

Foundation draft v1.0 · 2026-12-14

This roadmap is ordered by dependency and evidence. It deliberately has no calendar promises. No production implementation begins as part of this handoff. Later coding requires an instruction authorizing that next stage.

#### Milestone 0 — Foundation handoff

**Current completion:** concept brief, integrated GDD, decision register, feasibility report, scope, roadmap and compact chat handoff have been prepared. Document structure, score arithmetic, and archive contents are checked. No gameplay or technical proof is claimed.

Preserve the latest 50/20/10 split, exact checkpoint rollback, separate mixer, final 99, and sharing-last rule when transferring chats or reviewers. Older brainstorming is historical, not an alternative active specification.

#### Milestone 1 — Specify one playable month

**Design work, before implementation.**

- Define the raw, live-effect and transition scoring checks, aggregation across two suitable tracks, exact success comparison and accurate display rules.
- Confirm three scored gear slots and five wardrobe categories without exceeding 99.
- Define monthly battle slots and time charges for composition, revisions, gigs, work, crime, relationships and exploration.
- Build a cash-flow example with two-track preparation, living costs, purchases, event fees and a viable intended route.
- Define initial sounds, funds, first events and the opening checkpoint.
- Outline the first story situation from Brandon's writing and choose the fantasy premise to support it.
- Specify campaign versus profile save ownership and the treatment of mixer collection entries.

**Exit evidence:** a paper month can be followed without contradictory time or money; every score point has a defined origin; the first full set can be prepared; a failure has a clear reset outcome. Unresolved choices are explicitly recorded.

#### Milestone 2 — Prove audio and the editor

**After coding is authorized.** Evaluate a candidate engine/version and the minimum audio implementation.

- Build a small musical transport and editable patterns with contrasting original sounds.
- Demonstrate shared timing for two prepared tracks and a controlled handoff.
- Introduce a small meaningful live-effect set.
- Record CPU/load and timing observations under declared conditions; listen for discontinuity, undesirable transformations and mix problems.
- Confirm project save/load reproduces the same musical material.

**Exit evidence:** audio gates A–C in the feasibility report have recorded results, supported limits are stated, and the engine/language choice has a reason grounded in the proof. A screenshot or generated code diff alone is insufficient.

#### Milestone 3 — Prove scoring and exact restoration

- Implement the approved score model with reproducible result explanations.
- Exercise good performances and deliberately abusive cases: silence, hidden layers, effect spam, unsuitable second track and false tags.
- Demonstrate multiple musically distinct ways to obtain the final 99 within the declared rules.
- Add a minimal career calendar, finances, purchases, pack draw state and one branching story interaction.
- Save a legend checkpoint, change every relevant state category, and restore it exactly, including older campaign song data.
- Prove persistent mixer collection entries remain separate and cannot bypass campaign acquisition/time costs.

**Exit evidence:** score and checkpoint gates D–F pass under documented tests; no contradictory retained-choice behaviour remains. Severe arrest/reset flow and pre-first-legend fallback are defined.

#### Milestone 4 — Prove presentation and customization

- Choose the exact 2.5D world/actor pipeline after testing candidates.
- Demonstrate representative body adjustments, garment cuts, hair/accessories and animations.
- Establish cameras, layering/coverage rules, editable asset formats and review criteria.
- Measure the production effort for a representative garment, face, hairstyle and location treatment.
- Produce a small style reference that supports the cyberpunk/steampunk/fantasy mixture and readable music controls.

**Exit evidence:** customization gate G has results; original content quantities can be estimated honestly. No assumption that a shared skeleton automatically solves fitting remains.

#### Milestone 5 — Complete a connected chapter slice

Connect hub exploration, a legal job, an abstract criminal option, a shop, two-track creation, a gig/battle, a story consequence, legend progression and an exact reset. Include the lightning meter and an audible rival identity.

Use Brandon's approved scene writing rather than silently replacing his voice. Obtain feedback from the creative director and, where available, relevant music-making and RPG players.

**Exit evidence:** gate H passes; the team can demonstrate the loop end to end, explain remaining defects, and estimate further content from observed throughput. This is the point to decide a realistic release content budget and revisit unsupported targets explicitly.

#### Milestone 6 — Produce the campaign

- Author and integrate chapters, social/romance events, career ranks, rivals and story-choice endings.
- Expand original music content and style coverage using the proven editor/audio pipeline.
- Expand clothing and customization within the validated fitting workflow.
- Add progression unlocks and pack tiers, then balance income, costs, time and penalties.
- Validate each chapter as it is added, including reset and branch behaviour.

**Exit evidence:** a complete campaign exists across the intended paths; every asset has a source/editable version and provenance record; content quantities are tracked. The 10–15-hour non-composition target is measured using a stated definition.

#### Milestone 7 — Complete standalone mixer

Reuse the proven composer and performance-independent project model. Complete cross-career collection browsing, favourites, project persistence and creation outside campaign time. Test profile restoration and content-catalogue changes without importing mixer advantages into a campaign.

**Exit evidence:** a player can make and reopen mixer projects using the intended collected library, while campaign resets remain exact. No sharing infrastructure is needed to pass this milestone.

#### Milestone 8 — Balance, polish and release validation

Run the route/ending matrix, representative content seeds, repeated checkpoints, debt/rent/food boundaries, capture/jail paths, audio loads and declared hardware/device coverage. Verify score thresholds and perfect-score attainment, controls, readability, reduced stage-effect settings and recovery from interrupted saves.

Brandon completes start-to-finish playthroughs and acceptance. Record findings, fixes and residual limits. Prepare distribution only after selecting the target platform and release format.

**Exit evidence:** no known blockers in the supported release scope; the intended campaign, mixer and persistence work; claims match recorded evidence. Publishing remains a separate action requiring appropriate authorization.

#### Milestone 9 — Last-priority sharing

Only after the core is stable, decide whether sharing means local audio export, project-file exchange or a hosted service. Evaluate format, rights, compatibility, workload and ongoing cost. A hosted service is a new scope decision, not the assumed default.

**Exit evidence:** the chosen extension is useful and does not destabilize the core. It may be deferred beyond the initial release without contradicting the current priority.

#### AI-assisted review workflow

1. Select a bounded task linked to a decision or open item.
2. Make the concrete design or implementation change in the repository once authorized.
3. Record changed files, validation, limitations and affected decisions.
4. Have Claude review the same documented state through the intended GitHub workflow when that integration is available.
5. Resolve findings against evidence and the binding register; disagreement is not proof either model is correct.
6. Merge/publish only under the session's applicable authorization and repository process.

No actual Claude connection, repository write, test run or deployment is claimed by this roadmap.


## 7. Chat handoff

Continue Type001 from this Phase 1 foundation. Brandon Burd is creative director and expects to write approximately 90% of the story verbatim. Treat explicitly approved decisions as binding unless he reopens them. Challenge significant proposals with counterarguments and critical refinement. Preserve originality and feasibility; do not equate complexity with quality or invent evidence. No production coding has begun or is authorized by this handoff alone.

#### Established concept

A story-driven music-career RPG in a cyberpunk/steampunk world with fantasy elements welcomed. Players rise from streets/local clubs to major venues, arenas, professional raves and an original flagship festival. They create actual beats/full songs, compete through crowd response, manage money/food/rent, explore interactive 2.5D hubs, pursue relationships and make story choices that determine endings. No physical combat system is planned. Humour is irreverent; the world also includes crime, decay, heartbreak, defeat and possible deaths. The exact story, magic rules, cast and endings are Brandon's to develop.

#### Binding mechanics

- Hybrid music creator with guidance and flexible advanced freedom. FL Studio and its content are completely removed from the project plan.
- Randomness mainly affects purchased sounds and progressions, not critical tools or gear. Gear access follows fixed legend progression. General five-item packs, costlier genre-focused packs and cheaper drum packs are the concept; 10/15-item higher-tier packs and 7–8 genres are targets requiring a catalogue.
- The current musical score is **50 raw + 20 effects added during performance + 10 transitions into another suitable prepared track = 80**. Both tracks must suit the event. Five matching clothing pieces contribute 2 each, and suitable gear contributes 3 per scored slot. The remainder implies three gear slots, still awaiting explicit confirmation. **Total maximum: 99.**
- Targets: solo paid gig 50; regular battle 60; legend 85; late professional event 90; ordinary final boss **only 99 wins**. Rare scripted opponent-100 defeats advance the story. No hidden random loss after qualifying ordinary execution.
- Lightning introduces a crowd meter; duels use moving crowd response, solo gigs a filling meter. Live effects and transitions now matter to the full musical score. Earlier passive/full-80 proposals are obsolete.
- Four-week months. Creating a campaign song uses a week. Major activity options include a 9–5 job minigame and fictional drug dealing for street gangs, scaling with fame and risking fines/jail/extreme chapter reset. Exact other time costs and monthly event counting remain open.
- **Exact checkpoint after each legend. A reset restores ALL campaign state to that point**, including choices, songs, inventory, money, relationships, unlocks, calendar and random draw state. Choices after the checkpoint can change on replay. Do not preserve a locked-choice journal or automatically retain campaign songs.
- Separate mixer mode creates outside campaign time using a musical collection spanning playthroughs. Its own projects persist. Working proposal: collected sounds are profile data, while mixer content cannot bypass campaign acquisition/time. Exact membership is still open.
- **Sharing is the very last priority.** No hosted service or multiplayer is approved.

#### Targets and resources

Target 10–15 hours excluding music creation; exploration/interactions count, other timing needs definition. PC is intended, itch.io possible. Customization targets: 20–30 hairstyles, ten faces for each of two character presentations, chest/stomach/legs/hips-rear adjustments, about ten starter garments and roughly 100 store options. Counts are not pipeline-validated.

Resources are AI tools and tokens plus Brandon's direction and hands-on acceptance. Claude is intended to review progress through GitHub. No external cash/asset/staff budget or fixed weekly time is committed. No fixed deadline; one/two years was an aspiration, not an estimate.

#### Next useful work

Read the decision register, then specify one playable month: scoring rubrics, first two-track preparation, event time costs, legal income/living costs, pack catalogue and exact save ownership. Define the first story situation with Brandon. Evaluate audio/timing and art proofs before selecting an engine or promising the complete scope. Godot is only an evidence-backed evaluation candidate, not an approved engine.

No gameplay, sound, balance, asset or persistence proof has been performed. The deliverable package contains a GDD, feasibility report, register, scope and gate-based roadmap. Continue from it rather than restarting the genre/engine interview or reintroducing superseded checkpoint rules.
