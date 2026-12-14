# Type001 — Game Design Document

Foundation draft v1.0 · 2026-12-14

Status: integrated concept foundation. Binding decisions are identified in the decision register. Detailed balance, engine choice, asset production, and the authored story are unfinished. Recommendations below do not become binding simply by appearing in this document.

## 1. Product vision

A music-career RPG where composition, performance, and life decisions support one another. Players make tracks they can recognize as their own, use them to connect with specific audiences, and pursue a precarious career through an original cyberpunk/steampunk world with fantasy possibilities.

The player fantasy is authorship and ascent: starting with limited money and musical material, developing an identity, meeting rivals and allies, and becoming capable of commanding major stages. Financial pressure and narrative consequences keep success from feeling automatic.

### Design pillars

1. **Musical ownership:** meaningful control over audible results, with guidance that explains rather than silently replaces decisions.
2. **Readable performance:** preparation, live effects, transitions, clothing, and gear contribute under understandable rules.
3. **Consequential career:** time and money create tradeoffs; story choices shape relationships and endings.
4. **Creative constraints:** randomized sound content changes the material available without randomizing vital tools or blocking progression arbitrarily.
5. **Distinctive world:** technology, fantasy, humour, and decay share a coherent artistic direction.

### Audience and platform

Target audience: players attracted to music creation, RPG progression, unconventional humour, and authored character stories. Novices and experienced music-makers are both intended, but one interface may not serve them equally well without progressive disclosure.

PC is the intended direction; exact operating systems, controls, minimum specifications, pricing, and distribution are open. itch.io is a possibility. Online multiplayer is not an approved feature.

## 2. The recurring experience

### Campaign loop

Inspect the calendar and finances → choose a major weekly activity → acquire or develop musical material → prepare for a suitable booking → explore and make story choices → perform or compete → receive money, reputation, and consequences → challenge a legend when eligible → establish the next checkpoint.

### Performance loop

Read the event brief → prepare suitable tracks → rehearse the raw material and planned performance → equip clothes and gear → enter the stage → use effects and transitions at musical opportunities → receive a readable result.

### Creative loop

Acquire a sound or pattern → audition it → combine it with owned material → edit notes and rhythm → arrange sections → refine the mix → use the result in a campaign set or standalone mixer project.

The loops must remain connected. An economy dominated by repetitive work would bury the music. A composer detached from consequences would weaken the career. High scores determined mostly by tags would undermine authorship.

## 3. Setting and creative direction

The setting combines cyberpunk and steampunk directly. Fantasy elements are welcomed as a direction; wizard DJs are compatible with the emerging theme. No specific cosmology, species list, class system, or magic law has been approved.

**Candidate world rule:** structured sound can influence physical reality, with steam machinery providing power, digital systems providing control, and some performers shaping those effects through magic. This is a unifying proposal for Brandon to accept or replace.

Interactive hubs connect streets, housing, shops, work, social spaces, black-market contacts, and venues. Exact map, location count, traversal controls, and event geography remain open. The selected presentation is 2.5D; a seamless open world is not required.

The scene includes an original flagship festival and an original community ethos inspired by the social ideals of rave culture. Names and institutions should be created for Type001. No existing festival, franchise character, or protected musical recording is needed.

## 4. Story and relationships

Brandon is the creative director and expects to author approximately 90% of the story verbatim. The project should support that writing through continuity checks, event state, pacing, production planning, and implementation tools.

The intended narrative has character depth, several paths, multiple endings, humour, crime, loss, and moments of genuine defeat. Possible material includes romantic breakups, family death, corrupt institutions, back-alley violence, and dangerous vendors. These are possibilities, not a requirement to include every tragedy.

Endings follow actual story choices. The music genre, pack draw, and composition score must not secretly choose an ending. A battle can create the circumstances for a scene, but any ending-changing choice should be authored and recorded as such.

Romance and relationship options include male and female characters. Exact player-character options, relationship availability, cast size, and route structure remain open. Do not invent a finished cast or plot and attribute it to Brandon.

**Proposed narrative structure:** a central career spine with selected branch points and relationship variations, allowing consequences while keeping scene production finite. Full independent campaigns for every romance or moral path are not approved.

Story failure and systemic failure are distinct. A bad ending resolves an authored path. A severe economic or criminal setback can trigger a checkpoint restoration. Rare scripted defeats advance the story rather than forcing endless retries.

## 5. Four-week calendar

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

## 6. Economy, work, and crime

The player pays rent and buys food. The initial failure conditions include starvation, inability to meet rent obligations, and debt above 1,000 units. The chapter-retry rule now replaces the original total-career loss. Currency, costs, grace periods, debt accounting, and exact triggers remain open.

Income sources include solo performances, competitive rewards, a conventional job minigame, and fictional drug-dealing activities linked to gangs. Criminal opportunities begin at street level and can expand with fame. Arrest, fines, jail, and extreme situations can force a chapter reset.

Illegal income is represented as an abstract fictional risk/reward activity with choices and consequences. Specific minigame actions and risk values are undefined; real-world distribution procedures are unnecessary to the design.

Black-market performance equipment weakens opponents rather than allowing the player to exceed the score cap. Detection, severity, affordability, and its precise relationship to legal victory targets remain open. The confirmed final-boss requirement of 99 must not be silently bypassed.

**Recommended economic constraint:** a legal route remains financially viable. Criminal income can offer a different risk profile without becoming the only route that makes the campaign solvable. This is a recommendation requiring later economic modelling.

The minimum model must track opening cash, weekly income, event fees, predictable living costs, purchases, debt, and recoverable versus chapter-ending penalties. No prices or income rates are yet approved.

## 7. Hybrid music editor

### Approved direction

An approachable hybrid editor with flexible, almost unrestricted creative control. Players create beats and complete songs. FL Studio and its content are removed from the project; Type001's musical tools and original library are to be developed independently.

Referenced styles include EDM, house, trap, techno, rock, and lo-fi. Seven or eight genre categories are a possible target, not a finalized taxonomy. Styles can overlap; a single sound may support several contexts.

### Proposed editor foundation

- Tempo-based transport and a common musical timeline.
- Drum/pattern sequencing, editable note patterns, arrangement sections, and layered musical roles.
- Instrument presets and original sound material separated from note sequences and chord progressions.
- Level, pan, supported effects, and clear controls for arranging changes over time.
- Explained assistance for supported tempo, harmony, phrasing, and mix issues.
- Advanced editing that can release assistive constraints.
- Auditioning, favourites, undo/redo, and recoverable project persistence.

These are a proposed feature boundary. External plugins, microphone recording, arbitrary audio imports, and full commercial-DAW parity are not approved.

### Musical compatibility

Tempo alignment alone cannot guarantee musical compatibility. Supported material must be curated for usable tempo ranges, phrasing, harmonic context, role, and mixing behaviour. Assistance should be honest about its limits and should not treat deliberate distortion, repetition, or dissonance as universally wrong.

The ambition is hundreds of thousands of meaningful combinations. This is not a requirement for hundreds of thousands of separately authored samples. The number of distinct source assets remains open. Combinatorial counts do not prove musical quality.

### Campaign project cost

A newly created campaign song belongs to a paid week of campaign time. Editing/revision costs and the boundary between revising a song and creating a second one remain open. The player cannot bypass the week rule simply by relabelling an entirely different composition as an edit.

## 8. Randomized musical packs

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

## 9. Equipment, wardrobe, and event briefs

Gear access follows legend progression. An event may require a functional slot while accepting several qualifying items. A larger collection provides alternative creative approaches.

Three scored gear slots are the working interpretation of the nine-point allowance, with three points per qualifying slot. Exact slot count and categories still require confirmation. Five suitable clothing pieces contribute two points each. Candidate wardrobe slots are torso, legs, footwear, headwear/eyewear, and an accessory; these names are not approved.

Clothes have price, appearance, rarity, and scene affinities. The initial direction includes plain low-cost pieces without bonuses and rare coordinated outfits useful to several styles. Rarity can improve flexibility or appearance while preserving the two-point-per-piece ceiling.

**Proposed booking generation:** preserve venue identity and rank difficulty, choose an event brief with reachable alternatives among owned or realistically affordable shop content, then freeze it when posted. Optional aspirational bookings can remain inaccessible while at least one career route is viable.

Visible shop availability is insufficient if the player cannot afford an item before the event. Essential expenses and time must be included in that reachability check.

## 10. Performance and battles

### Event types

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

### Score budget

Let R be raw score, E live effects, X transitions, C clothing, and G gear:

**S = R + E + X + C + G**, with maxima **50 + 20 + 10 + 10 + 9 = 99**.

The former assistant breakdown of the musical 80 into 30/25/15/10 is superseded. The earlier suggestion that passive playback could automatically obtain the entire 80 is also superseded by the new live-performance requirements.

### Raw score: 0–50

Evaluates suitable prepared musical material against the event's brief. Detailed subweights are open. Proposed dimensions include audibly relevant musical roles, groove, phrasing, arrangement, and technically coherent playback. These are supported game criteria rather than universal judgements of artistic worth.

When two tracks are used, both must satisfy the event's required raw parameters. Raw score remains capped at 50 across the set; adding tracks must not multiply it. The exact aggregation method is open. A time-weighted or checkpoint-based evaluation of audible material is a candidate.

### Live effects: 0–20

Effects added during performance contribute up to twenty points. They must affect audible music and suit the event context. Merely equipping a device or leaving a hidden effect active should not automatically count as full live performance.

The initial supported effects, controls, timing windows, acceptable parameter ranges, and scoring rubric are open. Proposed controls use broad musical opportunities and quantized activation where useful, rather than assuming a mandatory twitch rhythm game. Assistance and accessibility behaviour need explicit approval.

### Track transitions: 0–10

The player transitions into another prepared track under the same event requirements. Proposed evaluation considers phrase placement, compatible tempo/harmonic context, level continuity, and the intended musical handoff. Exact checks and weighting remain open.

An empty second project, an inaudible track, or a file renamed to mimic a second track must not earn full transition points. Whether near-identical remixes count as separate prepared tracks needs specification.

### Stage flow

Read brief → prepare tracks and loadout → rehearse → lightning introduces the meter → rival exchange and player performance → effects and transitions influence crowd reaction → final result explains score and rewards.

The battle meter moves with crowd response. Solo gigs use a filling response meter. Its displayed motion must reconcile with the final score, rather than introduce random losses after a qualifying performance. Opponents need audible musical identities; exact exchange structure and presentation length are open.

### Arithmetic consequences

- Perfect raw music plus all clothing and gear reaches 69 without live effects or transitions.
- A legend at 85 requires at least 16 live points in that best-case preparation scenario.
- Without effects, the maximum is 79; legend success therefore requires effects.
- Without transitions, the maximum is 89; professional events at 90 require transition points.
- The final boss requires all 50 raw, all 20 effects, all 10 transitions, all 10 clothing, and all 9 gear points.

These constraints create a natural learning progression but do not prove good balance. A perfect-score finale requires transparent, achievable conditions with several valid musical approaches, tolerance for ordinary device latency, and accurate score display.

### Authored defeats

Rare scripted opponents can reach 100 while the player cannot exceed 99. These events should clearly resolve into subsequent story, rather than offer endless futile retries or silently pretend to be ordinary winnable bookings. Their economic and narrative consequences remain to be authored.

## 11. Career progression

The broad ascent is streets/local clubs → bars and larger venues → small arenas → major stages and raves → the flagship festival/final challenge. These are career directions, not an approved exact rank list.

Street Legend, Bar Legend, and Small Arena Legend are early examples. Exact names, count, qualification rules, unlock catalogue, and chapter duration remain open. Legend victories expand gear access and establish checkpoints.

Charm, Dominance, and Courage remain possible progression attributes or trees. No specific tree has been approved. They must have distinct functions and cannot silently increase the player's total beyond 99.

## 12. Failure and exact checkpoints

After each legend victory, save a complete campaign snapshot. A new-career opening snapshot is a necessary proposed fallback before the first legend.

On a chapter reset, restore that exact campaign point: calendar, money, debt, food state, inventory, gear access, pack draw state, event progress, relationships, story flags, choices, NPC outcomes, and campaign song projects. Anything acquired or created after the checkpoint is lost from the campaign. Choices made since then can be changed on replay.

There is no persistent locked-choice journal. The earlier retained-choice/reapplied-consequence proposal is explicitly rejected by the latest instruction.

Ordinary convenience saves, recovery after a crash, and voluntary save/load rules remain open. They must not accidentally replace the designated legend fallback or undermine the chapter-failure rule.

## 13. Separate mixer mode

Mixer mode lets players create music outside campaign time and progression. Its sound collection spans material acquired across careers. This persistent collection is distinct from the current campaign state.

Working interpretation: add sound/pattern identifiers when legitimately acquired, including those later lost from a campaign through reset. Whether merely seeing shop content qualifies is open. Mixer-created projects persist within mixer mode. Campaign songs are not automatically preserved or copied there after failure.

**Proposed isolation rule:** mixer projects and its broader collection cannot be imported into a campaign to bypass weekly creation costs or unlocks. This follows the campaign constraints but needs explicit confirmation before implementation.

Sharing is the very last priority. No hosted feed, account service, multiplayer, or sharing infrastructure is required for the core. Local export and exchange formats can be evaluated late without committing to a hosted platform.

## 14. 2.5D presentation and customization

Selected foundation: 2.5D. Candidate pipeline: painted/layered locations with controlled cameras and stylized real-time 3D actors, shared between exploration, performances, and wardrobe previews. A sprite-based alternative remains available if it better meets the visual requirements; the exact pipeline is not approved.

Customization targets: 20–30 hairstyles; ten faces for each of two character presentations; adjustments for chest, stomach, legs, and hips/rear; about ten starter clothing pieces; roughly one hundred store options. Separate authored garment shapes from material variants when counting work.

A common skeleton and controlled morph ranges can reduce duplication, but clothes still need matching deformation, layering rules, animation checks, and tests at supported extremes. Hair and accessories also require compatibility work. Character geometry does not earn additional score.

The sound and interface identity should support bass-heavy performance, readable crowd feedback, and the fantasy/industrial mixture. Lightning and stage spectacle should remain understandable and offer intensity settings. Exact controls, UI style, art bible, and animation budget are open.

## 15. Campaign length and replay

Target: 10–15 hours excluding music creation, including walking, interactions, and story. Whether stage performance time is included remains open. Total player time also depends on composition habits, retries, and optional work; no total-time promise is made.

Replay comes from different sound acquisitions, changed story choices, relationships, economic approaches, performance strategies, and endings. Randomizing the entire story or progression-tool structure is not required. Exact checkpoints allow a player to revisit decisions without restarting the entire career.

## 16. Completion criteria for the foundation

This document supplies an integrated concept and identifies consequential unknowns. Before production scope is locked, define the first playable month, score rubrics, calendar costs, first two-track learning sequence, initial economy, checkpoint schema, fantasy rules, core cast, and asset workflow. Technical proof gates and the release acceptance plan are specified in the companion reports.

## Final legend clarification (D-022, binding)
Teach the full performance requirements early in the relevant career year. The final legend represents the master of masters; only 99 wins. A prominent red pre-entry warning explicitly communicates the decisive stakes and that anything less fails. Both victory and defeat lead to authored endings. Opponent identity, gender and number remain undecided. Exact ending content and voluntary reload behavior are open. This final defeat is not automatically a chapter retry. See [independent review](INDEPENDENT_REVIEW.md) for nonbinding fairness recommendations.
