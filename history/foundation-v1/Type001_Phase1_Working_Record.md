# Type001 — Phase 1 Working Record

> Historical interview record. Read [the current decision register](../../docs/phase-1/DECISION_REGISTER.md) and [the current GDD](../../docs/phase-1/GAME_DESIGN_DOCUMENT.md) first. Earlier sections contain superseded proposals. The exported foundation linked below is the original v1.0 snapshot.

Version: 0.3 · 2026-12-14 · Phase 1 handoff

Status: Phase 1 concept session concluded at the creative director's request. The canonical consolidated foundation draft is [Type001_Phase1_Foundation_v1.md](Type001_Phase1_Foundation_v1.md), with a repository-ready document package and chat handoff. Section 12 below supersedes relevant round-2 material. No production coding has begun. Score-budget arithmetic and document/package consistency have been checked; no audio, scoring-system, economic balance, export, engine, or asset-pipeline tests have been performed.

## 1. Binding process requirements

| ID | Requirement | Authority |
| --- | --- | --- |
| C-001 | Phase 1 establishes a coherent, original, technically feasible game foundation. No production coding during discovery. | User's Phase 1 brief |
| C-002 | Explicitly approved decisions bind later work unless the user explicitly reopens them. Exploration and assistant recommendations do not constitute approval. | User's operating rules |
| C-003 | Significant proposals receive counterarguments and successive critical refinements. Identify contradictions, risks, weaknesses, and missed opportunities without equating complexity with quality. | User's operating rules |
| C-004 | Do not fabricate research, tests, capabilities, schedules, or certainty. Do not prematurely close brainstorming. | User's operating rules |
| C-005 | Maintain approved decisions and unresolved questions. At the conclusion deliver a comprehensive GDD, technical feasibility report, decision register, project scope, and development roadmap suitable for transfer into Type001's GitHub repository. | User's Phase 1 brief |

The initial concept was explicitly changeable. Round-2 decisions in section 11 superseded relevant initial possibilities; the final interview in section 12 subsequently superseded checkpoint semantics and the musical score allocation. Remaining assistant proposals are not approved. No engine or exact platform scope has been approved.

## 2. Reported resources and authorship

- Brandon is the creative director and expects to write approximately 90% of the story verbatim; preserve his authorship and seek story direction rather than substituting an unsolicited plot.
- Current collaboration: Brandon and OpenAI. Claude is contemplated but has not joined the project.
- Brandon reports owning FL Studio and other audio products, but explicitly removed FL Studio from the project in round 2. Its software and content are not a planned dependency or sound-library source. Build an original music system and content; engine/audio foundation selection remains open.
- The final resource statement is AI tools and tokens, with Claude intended to review through GitHub. No paid staffing, asset, external QA or hosted-service budget is committed. Weekly human time and production throughput remain unknown. There is no fixed deadline. The suggested one or two years is an aspiration, not an estimate or commitment. No cost or delivery estimate is justified yet.
- Likely PC release, possibly itch.io after satisfaction and testing. Both are provisional.
- Repository access, existing contents, and write authorization have not been checked in this round; this document is a transfer-ready checkpoint, not a repository change.

## 3. Creative director's initial proposals — historical round-1 snapshot

Read alongside section 11. In particular: randomization is now limited to musical content; total-career game over is replaced by legend checkpoints; endings follow story choices; FL Studio is removed; and 2.5D is selected as the visual direction.

| ID | Proposal | Details to preserve |
| --- | --- | --- |
| P-001 | Hybrid cyberpunk and steampunk setting | Weird, distinctive, bass-heavy identity. The causal relationship between both technologies is not defined. |
| P-002 | Rising music-star career | Start at streets/local club nights, progress through venues to major raves and a fictional festival inspired by the scale of Burning Man. An original counterpart to PLUR is contemplated. |
| P-003 | Actual music composition | Make beats and full songs: EDM, house, trap, techno, rock, and lo-fi are references. Think FL Studio with direction and a campaign, rather than merely matching notes in existing songs. |
| P-004 | Very large musical possibility space | Hundreds of thousands of musical options, intended to work together through BPM and professional tools. Whether this means combinations, presets, samples, or distinct assets is unresolved. |
| P-005 | Supportive creation experience | The game helps players make good music. Amount of automation and player control are undecided. |
| P-006 | Crowd-based duels | Win by receiving a stronger audience response than rival DJs. No physical combat. The player's actions during a performance are unresolved. |
| P-007 | Audience and equipment strategy | Choose events; play what their audiences want. Required packs or genre tools can gate victory. Purchases are interpreted as in-game progression, not a proposed real-money store. |
| P-008 | Career bosses | Street Legend, Bar Legend, Small Arena Legend, and further ranks are examples, not finalized names or count. |
| P-009 | Financial survival | Pay rent and buy food. Starvation, failure to pay rent, or debt exceeding 1,000 can end the game. Currency, grace periods, debt definition, and restart rules are undecided. |
| P-010 | Randomized careers | Available music packs vary between runs so players create differently. Whether starting kits, shops, rewards, or all content vary is undecided. |
| P-011 | Deep, dark authored story | Persona 5 is a reference for storytelling/depth; Dark Souls is an additional story reference whose specific meaning needs clarification. |
| P-012 | Crime and corruption | Crimes, bribes, illegal performance technology, detection, and fines. Systems and narrative consequences are unspecified. |
| P-013 | Hub exploration | Overworld leading to interactive local areas; Persona and Final Fantasy X-2 are spatial references. No camera, 2D/3D format, or open-world requirement is approved. |
| P-014 | Calendar-based pacing | Up to two battles per in-game month. Calendar lists events across ranks; creating a song uses one in-game week. Monster Rancher Advance is a pacing reference. |
| P-015 | Social or performance progression | Charm, Dominance, and Courage may become skill trees. Their roles and overlap are unresolved. |
| P-016 | Branching outcomes | Multiple paths, endings, and ways to fail. Number and branching structure are undecided. |
| P-017 | Tone and audience | People who enjoy music creation and RPGs; crude, irreverent humour referencing Tony Hawk's Underground and South Park. Tone boundaries are unresolved. |
| P-018 | Campaign length | Aspirational 10–15 hours excluding music creation; includes walking, interactions, and story. Whether performances count is unresolved. |
| P-019 | Relationships | Male and female love interests, chosen by the player. Cast size, route depth, and player-character structure are undecided. |
| P-020 | Character creator | Approximately 20–30 hairstyles, ten faces for each of two gender presentations, sliders for chest, stomach, legs, and hips/rear. Exact rigs and presentation are undecided. |
| P-021 | Clothing economy | Approximately ten starter pieces and another hundred shop options, with differing prices, appearance, rarity, and crowd/genre bonuses. Example rare coordinated rock/techno outfit: spiked leather jacket, black Satan jeans, neon black boots, and black Flaregago glasses. All names and counts provisional. |
| P-022 | Optional track sharing | Share player-created tracks if desired. Audio export, project-file exchange, hosted sharing, and online multiplayer are separate possibilities; none selected. |

## 4. Working concept statement — assistant synthesis, not approval

A story-driven music-career RPG in which players compose their own tracks, choose opportunities, manage a precarious livelihood, and compete for audiences within an original cyberpunk/steampunk scene.

The possible distinction lies in integrating composition with authored characters, career consequences, and identity. Market originality, audience size, commercial demand, and willingness to pay are not established.

## 5. Critical refinement passes — proposals, not decisions

### 5.1 Composition system

1. Initial ambition: extremely large sound library, universal compatibility, professional controls, assistance for beginners.
2. Challenge: BPM alignment does not ensure harmonic, rhythmic, timbral, structural, or mix compatibility. More source sounds increase curation and interface costs. Compatibility does not guarantee a compelling song.
3. Candidate refinement: a common musical timeline and constrained instrument/clip roles; tempo ranges, harmony-aware transformations, phrase alignment, mix safeguards, genre-aware presets, and explained coaching. Prefer a coherent combination space to an unmanageable list of assets. Advanced freedom remains an open decision.
4. Counterargument to the refinement: strong constraints may flatten different musical styles and undermine ownership. Assistive transformations should be understandable and their scope decided with the creative director.
5. Evidence gate for a later prototype, after Phase 1: novice users can create something they want to replay, experienced users can make audibly distinct results, and technically supported combinations remain usable at their supported tempos. No such result is claimed now.

### 5.2 Battle scoring and musical agency

1. Initial ambition: the better-received DJ wins; gear and audience preferences matter.
2. Challenge: metadata-only scoring rewards shopping or tags instead of composition. A universal objective musical-quality score is not a credible design premise.
3. Candidate refinement: contextual audience preferences, audibly relevant arrangement/performance decisions, limited gear/social modifiers, and explanations for crowd response. Separate basic eligibility from successful performance. Different styles may reward different structures, repetition, distortion, or intensity.
4. Further refinement: audiences can contain different groups, with shifts over a set and consequences for identity versus popularity. Bosses expose specific musical problems instead of merely requiring higher stats. Keep the number of interacting preferences small enough to read.
5. Counterargument: richer crowd simulation can become opaque and may require too much live intervention. Decide whether battles emphasize preparation, real-time performance, or both before specifying the scoring system.
6. Evidence gate: audible changes should explain score changes; silence, duplicate-layer spam, clipping, and expensive clothes should not trivially defeat a coherent performance. Rivals should operate under compatible scoring rules. No tests performed.

### 5.3 Calendar, survival, and randomized replay

1. Initial ambition: two monthly battles, week-long composition, living costs, harsh failure, randomized packs.
2. Challenge: limited earnings plus mandatory purchases can create a debt spiral or an unwinnable seed. Long authored story and full-run restarts may frustrate one another. If all four weeks are consumed by two compositions and two gigs, relationships and exploration need an explicit time rule.
3. Candidate refinement: show event requirements and financial risk before commitment; ensure access to a viable earning route; provide a coherent basic musical kit; randomize available creative choices within compatibility and progression constraints.
4. Further refinement: keep an authored narrative spine while varying opportunities, tools, relationships, and selected consequences. Determine whether failure rewinds an event, chapter, or whole career. Consider keeping player-created tracks outside career-loss state.
5. Counterargument: guaranteed recovery and frequent retries can erase the precarious-career fantasy. The desired severity must come from the creative director, followed by economy modelling and playtests.

## 6. Risks and unanswered feasibility gates

| ID | Risk | Consequence | Next resolution |
| --- | --- | --- | --- |
| R-001 | Composer scope resembles a DAW | Audio scheduling, tools, usability, export, persistence, and sound curation can dominate the project | Decide depth and build proof criteria before engine selection |
| R-002 | Claimed universal musical compatibility | Misleading promise or bland constraints | Define supported combinations and assistance; later listen-test |
| R-003 | Crowd scoring can ignore music | Core fantasy becomes a gear checklist | Specify audible decision-to-score relationships and exploit cases |
| R-004 | Random packs plus strict financial failure | Unwinnable runs and loss spirals | Model costs, earning cadence, unlocks, seed guarantees, and retry rules |
| R-005 | Long story plus full-run failure | Repeated dialogue and loss of player investment | Decide restart scope, scene skipping, and track preservation |
| R-006 | 3D body sliders plus clothing catalogue | Mesh fitting, animation, clipping, UI, and asset production multiply | Choose visual format, camera, rigs, and asset pipeline |
| R-007 | AI assistance mistaken for production capacity | Unreliable delivery expectations | Establish human time, skill, budget, asset sources, and validation duties |
| R-008 | Plugin/sample redistribution rights | Reusable sound library may need different permissions than finished music | Itemize intended content, verify licences, or author/commission suitably licensed material |
| R-009 | Several genres and player skill levels | Generic tools may underserve rock or intimidate novices | Define first audience and compositional vocabulary |
| R-010 | Story, humour, and romance increase branches | Writing, scene integration, state tracking, and QA grow | Define cast, branch topology, and production presentation |
| R-011 | Hosted sharing broadens service scope | Backend, moderation, availability, and content-rights work | Separate local export from hosted sharing and defer commitment |
| R-012 | One successful playthrough treated as complete QA | Alternate routes, seeds, failed events, and saves remain untested | Later use route/state coverage, seed tests, audio regression, and external target-player feedback |

No credible completion date, budget, or engine recommendation is recorded. Limited hubs, constrained composition, selective branching, and reusable visual assets are plausible cost controls; none is yet approved.

## 7. Round-1 interview questions — historical

Many questions below have been answered in part or in full. Section 11.10 is the current unresolved-question register. Do not ask again whether the editor is a hybrid, whether failure resets the whole career, whether FL Studio is included, whether story choices determine endings, or whether 2.5D is preferred.

| ID | Question | Why it changes the foundation |
| --- | --- | --- |
| Q-001 | Is creation primarily arranging compatible loops, programming original notes/drums, or a hybrid? What should the first satisfying track take in real time? | Determines the audio engine, interface, audience, teaching, and production scope |
| Q-002 | During a duel, does the player actively mix/effect/trigger music, make paced decisions, or present an already-created track? | Determines whether the game needs precise real-time performance systems or mainly preparation and judging |
| Q-003 | Does game over restart the whole career, a chapter, or an event? Should independently saved songs always survive? | Resolves narrative investment, replay, fairness, and data separation |
| Q-004 | What central conflict should the story explore, and what specifically is wanted from Dark Souls: environmental storytelling, ambiguity, tragic characters, oppressive atmosphere, or another feature? | Prevents writing someone else's story or mistaking difficulty for narrative direction |
| Q-005 | Is full 3D with flexible bodies essential, or are fixed-camera stylized scenes / layered 2D acceptable? | Sets the biggest art and customization cost multiplier |
| Q-006 | What is the available cash budget and weekly human time, and is there any deadline? | Required before a reliable first-release scope or roadmap |
| Q-007 | Does equipment create hard entry gates, hard victory gates, advantages, or alternative approaches? | Determines the role of skill, money, and creative expression |
| Q-008 | How is in-game time charged for performances, exploration, relationships, revisions, food, and paid work? | Determines whether the calendar is playable and financially viable |
| Q-009 | What does 100,000+ options mean: assets, presets, or combinations? Which styles are essential at launch? | Determines library size and audio-content production |
| Q-010 | How many career ranks, major rivals, locations, companions, and endings are necessary? | Determines content scope after the central loop is chosen |
| Q-011 | Must sharing mean local audio export, project-file exchange, or a hosted feed? | Separates a creative feature from an online service |
| Q-012 | What does the fictional scene's ideal of community require, and how should competitive battles test it? | Links setting, career choices, and story without inventing the plot |

These were the round-1 priorities. Refer to section 11.10 for the next questions. No whole-concept approval is inferred.

## 8. Round-1 research checkpoint — historical

Checked 2026-12-14. Primary sources only. These establish specific existing capabilities and licence text, not Type001 feasibility or market demand. The FL Studio material is retained only as historical rationale: FL Studio was subsequently removed, so do not reopen its inclusion or repeat its licensing debate unless the creative director does.

1. Image-Line, Terms of Use, Digital Content & Tools / Restrictions on use: https://www.image-line.com/image-line-software-eula . The terms distinguish original musical works from redistributing content as reusable sound packs, sample-based products, instruments, and software. Exact contemplated uses and third-party products require review; do not upload proprietary installers or assume sample-library rights from a personal software purchase.
2. Image-Line, Copyright & Included Content: https://www.image-line.com/fl-studio-learning/fl-studio-online-manual/html/app_copyright.htm . Much included content is cleared for musical productions, with exclusions including demo-project material. This does not by itself establish permission for a player-facing reusable library.
3. Xbox Wire, Introducing Fuser, 2020-02-26: https://news.xbox.com/en-us/2020/02/26/introducing-fuser-a-revolutionary-new-music-game-experience/ . The official announcement describes blending vocals, bass, beats, and riffs, crowd requests, timing objectives, sharing, and progression. These elements alone are not unique to Type001. No sales or audience-demand inference is made.
4. KORG, KORG Gadget for Nintendo Switch: https://www.korg.com/us/products/software/korg_gadget_for_nintendo_switch/index.php . Describes a game-like music studio, instrument gadgets, sequenced music, and scale mode. Music creation framed as play already exists; the proposed differentiator is its particular integration with authored career consequences.

## 9. Proposed next phase-1 work

1. Resolve the round-2 ambiguity and proposal questions in section 11.10. Respect the already selected decisions in section 11.1.
2. Refine two or three coherent foundation alternatives, with failure cases, resource demands, and tradeoffs.
3. Define one representative playable career month on paper, including financial flows, composition actions, an event, relationships, and consequences.
4. Specify composer, crowd, and calendar validation criteria; no implementation before the agreed discovery gate.
5. Develop story structure from Brandon's direction and determine presentation/asset requirements.
6. Evaluate engine/audio-pipeline candidates against settled needs using current primary documentation.
7. Establish measurable release scope and a staged roadmap; assemble the final transfer package only when major questions are resolved.

## 10. Change log

- v0.1: preserved the creative director's first concept, distinguished binding process instructions from provisional features, recorded critical refinements and verified source limits, and opened foundation questions. No feature approvals inferred.
- v0.2: recorded round-2 selections, removed FL Studio from the active plan, narrowed randomization to musical content, added chapter-checkpoint semantics, checked the 80/10/9 score budget, and developed battle, pack, equipment, fantasy, and 2.5D candidates. No new implementation or playtesting performed.
- v0.3: final interview accepted performance engagement and specified raw 50/effects 20/transitions 10; replaced retained choices and song-preservation proposals with exact campaign rollback; added standalone mixer, sharing last, four-week work/crime activities and AI/token resource baseline. Compiled the final Phase 1 foundation package at the user's request. No production coding or gameplay proof performed.

## 11. Round-2 decision register and refined proposals — historical where superseded

Read section 12 first for the final instruction. In particular, the 30/25/15/10 music rubric, retained-choice journal, automatic preservation of campaign songs and any recommendation to keep interviewing instead of producing the handoff are superseded. They remain below only to preserve the refinement trail.

### 11.1 Selected directions — binding unless reopened

| ID | Decision | Boundary / unresolved detail |
| --- | --- | --- |
| D-001 | Hybrid music creation with flexible, almost unrestricted creative freedom. | A practical editor feature boundary is still required; this does not imply arbitrary plugin hosting, live recording, or every feature of a commercial DAW. |
| D-002 | Randomization applies mainly to purchased musical content, not progression-critical kits, tools, or equipment. Gear access follows fixed legend progression. | Exact starting sounds, catalogue, unlock tiers, and shop schedules are not set. |
| D-003 | Support random-content packs, more expensive genre-focused packs, and cheaper separate drum packs. Five-item packs are the initial example; larger ten- and fifteen-item packs appear at higher career levels. | Exact genre count, item distribution, prices, and rank thresholds remain open. Packs are an in-game economy proposal; no real-money sales are introduced. |
| D-004 | Failure retries the chapter from the last legend/progression checkpoint. Story choices remain intact; progress acquired after that checkpoint is lost. Total-career game over is removed. | Detailed chronology, consumed costs, song preservation, locked bad endings, and exact saved-state categories need the semantics below approved. |
| D-005 | Different endings result from actual story choices, rather than the musical genre or score itself. | Battle events can inform scenes, but must not secretly substitute music metrics for the intended ending-choice rules. |
| D-006 | 2.5D is the preferred visual foundation. | 2.5D alone does not specify layered sprites versus stylized 3D actors, or solve body/clothing fitting. |
| D-007 | Remove FL Studio from the project plan. Develop original music tools/content. | Game engine, audio foundation, and asset-production methods remain open. No requirement to write a new general-purpose engine is inferred. |
| D-008 | Player score is capped at 99: composition up to 80, five clothing pieces up to 2 each, and qualifying gear up to 3 each. | Reaching 99 through this formula implies three scored gear slots; the slot count is an inference requiring confirmation. |
| D-009 | Base targets: solo paid gig 50, regular battle 60, legend 85, late professional performance 90, and the ordinary final boss requires 99. Appropriate preparation should guarantee ordinary success. | Final-boss 99 was explicitly confirmed in the follow-up answer. These are selected design numbers, not validated balance. Lower-event equality and fractional-score display need exact specification. |
| D-010 | Rare scripted defeats may involve an opponent reaching 100 while the player cannot exceed 99. | The narrative-loss flow, resource consequences, and player messaging are unapproved. Such losses must not become an endless ordinary retry loop. |
| D-011 | Black-market performance equipment reduces opponent statistics instead of increasing the player's score beyond the legal gear contribution. | Debuff magnitude, detection, penalties, and interaction with fixed victory targets are undecided. |
| D-012 | Dark story possibilities include decay, crime, corruption, relationship breakups, major defeats, and deaths, including possible family deaths or back-alley violence. | These are tonal permissions and candidate events, not a requirement that every tragedy occur. Exact plot remains Brandon's. |
| D-013 | There is no fixed deadline. | A possible one- or two-year development horizon is an aspiration; budget and weekly human time are still unknown. |

The last-boss ambiguity was resolved through a direct follow-up: the creative director selected **Only 99 wins** for the ordinary final battle. The earlier 98 reference is superseded. A qualifying 99 succeeds in this ordinary event; rare scripted opponent-100 defeats remain a separate narrative category. Do not reopen 98 as the active final target.

### 11.2 Battle proposal — staged musical response with optional live arrangement

Status: assistant offer for review; not yet approved.

Refinement history:

1. Static whole-song judging is readable but risks producing a long passive score reveal.
2. A continuously reactive crowd is more theatrical but can become a hidden rhythm game or introduce random loss despite perfect preparation.
3. Proposed synthesis: a planned musical set plays automatically; clearly signposted musical-section windows allow optional live rearrangement. The crowd reacts to those audible sections. A prepared set that reaches the contract target can succeed without mandatory twitch inputs or hidden randomness.

Proposed event flow:

1. The booking shows the venue's identity, musical brief, alternate equipment-slot requirements, base target, fee, payout, and any known restrictions.
2. The composer/preparation view explains which requirements are met and which could improve. It provides an estimate, not a guaranteed measured quality claim, until tested.
3. Lightning introduces the battle meter as requested. A short rival introduction establishes a signature approach; rival musical activity should be represented audibly, not only by a number.
4. The player's set is evaluated over weighted musical sections. The meter indicates the running margin against the rival/event standard. Audience preferences and the rival's authored challenge shape the brief; they do not secretly change the advertised target mid-event.
5. Optional live choices can mute/reintroduce stems, choose an already-prepared variation, or trigger an arranged transition at a phrase boundary. They change the musical contribution within its 80-point ceiling; they do not create extra score beyond 99. Their exact feature set remains open.
6. The final result shows music, clothing, and gear contributions, plus specific reasons for audience response. Solo gigs use a filling response meter rather than a rival tug-of-war.

Candidate musical-score allocation, not approved:

| Component | Maximum | Intended evidence |
| --- | --- | --- |
| Event musical brief | 30 | Audible use of requested groove, sounds, and broad energy/tempo qualities, with alternative valid approaches |
| Arrangement and development | 25 | Musical roles and sections build an event-appropriate arc; genre-appropriate repetition is allowed |
| Musical coherence | 15 | Phrasing, rhythmic relationships, and intentional harmony within supported contexts; avoid blanket penalties for expressive dissonance |
| Mix and audibility | 10 | Relevant parts can be heard; silence, clipping, or layers hidden at negligible volume do not earn full contribution |
| Clothing | 10 | Five event-suitable pieces, 2 each |
| Gear | 9 | Three suitable functional slots, 3 each — inferred slot count pending |

This is a designed game rubric, not an objective ranking of musical art. A free editor makes some broad judgements harder to justify; build the rubric around inspectable musical information and clearly defined supported behaviours. An engine can store notes, patterns, roles, section markers, and active durations without pretending to understand all possible audio. Whether this rubric feels good requires later listening and player tests.

Meter consistency candidate: music has section scores m_i in [0,80], with authored evaluation weights w_i summing to 1. With clothing C, gear G, and target T, the final total is S = sum(w_i*m_i) + C + G. A running signed margin can be derived from sum(w_i*(m_i+C+G-T)) over completed sections. At the end it equals S-T. This allows real swings without inventing random outcomes. Internal calculation details need not be shown to players. This equation is a paper consistency model, not production code or a proven scoring algorithm.

Remaining critique: optional live choices can become decorative if the planned score already guarantees the result. They need expressive and recovery value, and players must decide how much active performance they want. Opponent audio must support the battle fantasy; turn-taking versus exchange structure is unresolved. Repeated song reuse, adaptive rival behaviour, and paid-gig length are also unresolved.

### 11.3 Score-budget consequences — arithmetic checked only

Assuming the inferred three gear slots: 80 + (5 * 2) + (3 * 3) = 99.

| Event | Target | Minimum music with all 19 preparation points |
| --- | --- | --- |
| Paid gig | 50 | 31/80 |
| Regular battle | 60 | 41/80 |
| Legend | 85 | 66/80 |
| Late-career professional event | 90 | 71/80 |
| Final boss / perfect player result | 99 | 80/80 |

- With no clothing or gear contribution, even perfect music reaches only 80, so legend victories necessarily require career preparation under this scheme.
- At the confirmed final target of 99, every clothing and gear contribution is mandatory, together with the full 80 musical points. Missing one 2-point clothing contribution caps the result at 97; missing one 3-point gear contribution caps it at 96; losing one musical point caps it at 98.
- The final requirement leaves no score-budget tolerance. Its musical rubric should therefore allow multiple valid arrangements and understandable completion conditions; the requirement must not depend on hidden aesthetic precision or misleading rounded displays. This is a recommendation for satisfying the approved 99 target, not a change to it.
- A target at or above 100 is mathematically unwinnable. Use it only for the approved rare narrative-loss category, with story progression instead of ordinary chapter failure.
- Arithmetic does not establish fairness, fun, or difficulty. The percentages are best understood as game performance points, not a literal measured percentage of audience members.

### 11.4 Functional equipment slots and stable event identity

Status: assistant refinement of the user's required-or-alternative equipment proposal.

- Advertise functional requirements rather than a named compulsory item. A slot such as low-end control might accept different devices; their creative/audio affordances can differ while the successful slot contributes the same 3 points.
- Keep a fixed progression catalogue unlocked through legend advancement. Random sound packs do not control whether a vital tool exists.
- Venue identity, rank difficulty, and the pool of possible briefs remain stable. Before posting an event, select a suitable brief variant with at least one reachable preparation path through owned content or realistically affordable shop content. Freeze the brief once posted.
- Do not continuously tailor every event to the player's current favourite loadout. That would erase venue identity and make purchases feel pointless. Aspirational optional events can remain out of reach; the career must still have a viable earning/progression route.
- A shop item being visible is insufficient proof of reachability: cash, essential costs, timing, and any guaranteed earning opportunities must be considered.
- Example only: a musical brief asks for a controlled low end, a textured lead, and a distinct final-section lift; several instruments, patterns, or arrangements can satisfy it. The required tools and the musical solution are separate concerns.

Black-market consistency proposal: a bounded debuff can reduce the opponent's effective resistance/target while leaving the player's 99-point ceiling intact. Example: a baseline legend target of 85 could become 82 for a particular illegal rig. This is a proposed explicit exception to the ordinary legal target, not an approved new number. Solo gigs have no opponent to debuff. If the 85-point minimum must remain absolute even with sabotage, another consequence for opponent debuffs must be chosen or they may provide no useful benefit. No hidden change to the selected base thresholds is authorized.

### 11.5 Random musical packs with reusable musical parts

Status: selected pack concept plus assistant refinements pending approval.

| Pack | Selected direction | Proposed improvement |
| --- | --- | --- |
| Discovery | Five random musical items across eligible genres | Show eligible pool/categories and avoid exact duplicates while unseen eligible content remains |
| Focused | Higher price for five items in a selected genre | Optionally select sound versus progression, or a broad musical role, without selecting exact items |
| Drums | Separate and cheaper | Keep rhythm content affordable so basic groove-building is not a bottleneck |
| Arena | Larger ten-item packs at higher ranks | More breadth and structured item mix rather than ten repeated variants of one role |
| Highest tier | Fifteen-item packs | Broader combinations and advanced sound designs; do not inflate the player score cap |

The item vocabulary should distinguish timbre/instrument presets, note patterns/chord progressions, and drum content. Progressions expressed as editable musical data can be revoiced across owned instruments; instrument sounds can play many patterns. This separates what a part plays from how it sounds, expanding useful combinations and extending the value of early content.

Assisted mode can align supported tempo, key/scale, and phrases; advanced controls can release those constraints. Near-unrestricted editing cannot also guarantee that every possible result sounds good. The coach should explain suggestions and preserve user agency. Arbitrary external-plugin support and audio import are not assumed.

Pack access remains fixed by career progression. Content draws are seeded and preserved by checkpoint/purchase identity so reloading the same state and making the same purchase does not silently reroll its contents. Exact duplicate handling after a finite pool is exhausted still needs a rule; unique content is not infinite. Larger packs must not empty a small genre pool prematurely.

Counterargument: anti-duplicate and targeting guarantees reduce surprise; large packs can overwhelm discovery. Consider auditioning rewards in small groups and keeping useful favourites easy to find. No prices or content quantities are balanced yet.

### 11.6 Legend checkpoints and retained choices

Selected rule: restart at the last legend checkpoint; retained story choices stay intact; later career progress is lost.

Proposed exact semantics, pending approval:

| State | Retry behaviour |
| --- | --- |
| Money, inventory, gear, calendar, rank and other simulation values | Restore the legend checkpoint snapshot, including assets already held at that point |
| Later economic transactions and performance rewards | Undo with the snapshot; they must be earned or paid again during replay |
| Story decisions already made | Preserve a locked choice journal, so replay does not offer different choices |
| Consequences tied to those decisions | Reapply at the appropriate scene/time, with their associated costs and rewards exactly once in the replayed timeline |
| Later unheard scenes or decisions | Remain undecided |
| Created songs | Preservation is unresolved; recommend an independent creative archive while campaign use depends on currently available content |
| Seen dialogue | Allow optional skipping/recap while preserving the relevant outcome |

Why the distinction matters: retaining a bribe's favour flag while restoring its spent money creates a free benefit. Retaining a death flag while replaying an earlier scene that requires the living character can corrupt chronology. A locked decision plus appropriately replayed consequence preserves the chosen path without importing contradictory future state.

A story choice that resolves into a bad ending should resolve as an ending, rather than automatically retrying an identical fatal choice forever. Whether chapter selection or a new career permits changing such choices remains open. The game must distinguish retryable performance/economic setbacks from terminal authored story outcomes.

Checkpoint scope remains unproven until the number and duration of legend chapters, song creation time, and calendar flows are defined. Two monthly battles does not automatically define the frequency or time cost of solo paid gigs or contender events.

### 11.7 Fantasy possibility and dark narrative

Fantasy is an open creative possibility, not an approved requirement. The creative director specifically floated wizard DJs.

Candidate unifying premise: musical structures interact with magic; steam machinery provides physical power, cybernetics provide precise control, and performers shape effects through sound. This could support magical stagecraft, illicit resonance devices, and institutional control of performance without adding physical combat or a separate spell-combat game.

Counterargument: unrestricted magic can make existing technology and financial stakes feel arbitrary. Give magic clear limits, costs, and consequences if selected. Human-shaped magical performers can initially share the customization pipeline; additional species and incompatible bodies would create separate art costs and are not assumed.

Darkness should arise through developed relationships, motives, institutions, and consequential decisions. Family deaths and relationship loss remain optional story material, not a quota. Back-alley violence can be an authored outcome or a legible risk; arbitrary untelegraphed death can undermine agency and the retained-choice retry model. Romance route count and exact relationship availability remain open.

### 11.8 2.5D world and customization proposal

Selected direction: 2.5D. Proposed implementation candidate, not an engine decision:

- Layered or painted environments with controlled cameras, limited depth, and authored interaction zones.
- Stylized real-time 3D performers placed in those scenes, reusing the same actors for exploration, stage shots, wardrobe previews, and suitable portraits. This is one 2.5D approach, not the only one.
- A shared animation skeleton wherever compatible. Faces and hairstyles are modular targets; each still requires authored assets and compatibility checks.
- Preserve the desired chest, stomach, leg, and hip/rear adjustments as controlled art-directed ranges rather than promising arbitrary proportions. Clothing needs matching fitting/deformation work and checks across supported combinations; a shared skeleton does not solve this automatically.
- Author garments from a small set of compatible base cuts and attachment rules. Define coverage/layering rules, such as a jacket hiding the underlying torso garment where appropriate, to reduce clipping complexity.
- Five scored clothing slots are required by the score direction; a candidate set is torso, legs, footwear, eyewear/headwear, and accessory. Exact names and stacking rules remain open. Hair, face, and body shape do not need to become additional scored slots.
- Clothing can express several scene affinities, with a maximum of 2 points per qualifying piece. Rarity can expand useful affinities, appearance, or availability without exceeding the 10-point clothing cap. Cheapest items granting zero bonus remains an initial proposal, not a newly changed decision.
- Cosmetic targets remain approximately 20–30 hairstyles, 20 total faces, ten starter clothing pieces and about 100 shop options. These are original aspirations, not yet a validated production count. Distinguish authored garment shapes from colour/material variants in scope estimates.

Refinement history: fully bespoke character/outfit artwork scales poorly; layered 2D wardrobes can still multiply facing/animation work; the proposed shared stylized 3D actor inside a constrained 2.5D world reduces those particular duplication costs while retaining an actual garment-fitting workload.

Later proof gate: one body spanning the supported slider extremes, a few different garment cuts, representative hair, and a small animation set must work together before committing to the full catalogue. No asset or engine proof has been performed.

### 11.9 Updated risk assessment

- R-004 narrowed: progression tools are no longer randomized, substantially reducing the original kit/gear deadlock concern. Affordability, sound-pool composition, and reachable event requirements still need modelling.
- R-005 replaced in part: full-career loss is removed. New risks are locked-choice chronology, duplicated economic consequences, irreversible bad-ending loops, and long replay between legends.
- R-006 narrowed in environment scope by 2.5D, but adjustable bodies and clothing fitting remain substantial.
- R-008 FL Studio dependency is closed by removal. Original assets still require provenance records and an eventual licence allowing intended player exports; no FL Studio review remains on the active critical path.
- R-013 resolved: the user explicitly confirmed that only 99 wins the ordinary final boss. The former 98 reference is superseded. New validation concern: perfect-score completion must be achievable through legible musical requirements and multiple valid arrangements.
- New R-014: black-market opponent reductions need an explicit relationship to fixed event thresholds; otherwise they may be mechanically ineffective or silently violate the stated rules.
- New R-015: the confirmed 99 final target mandates all five clothing, all three inferred gear contributions, and all 80 music points; clothing identity versus optimization and musical creative freedom need deliberate handling.
- New R-016: near-unrestricted composition and an automatic musical rubric can conflict; score only defined supported behaviours and validate perceived fairness.
- New R-017: deterministic pack draws plus checkpoint rollback must prevent accidental reward rerolls or duplicate acquisition, without changing the approved random-content concept.

### 11.10 Current unresolved questions and proposal approvals

| ID | Open item | Current recommendation / consequence |
| --- | --- | --- |
| Q-013 — RESOLVED | Final-boss ambiguity resolved: only 99 wins. | Direct follow-up answer; do not ask again. Opponent 100 is reserved for the separately selected rare scripted-loss category |
| Q-014 | Confirm three scored gear slots, inferred from the 99-point budget. | Three active scored slots can coexist with a larger collected gear catalogue |
| Q-015 | Approve, revise, or reject the staged set with optional live arrangement, musical score breakdown, and meter driven by musical sections. | This offer does not assume a mandatory rhythm minigame or prove the scoring works |
| Q-016 | May illicit gear reduce the effective rival target below the base legal target? | Needed for the proposed opponent-debuff design to matter; any magnitude remains unapproved |
| Q-017 | Preserve independently created songs after a checkpoint retry? | Recommend preservation for listening/export; campaign use depends on restored content availability |
| Q-018 | Do locked choices replay their consequences and costs at the correct moment after a chapter reset? | Recommended to preserve choice continuity without free bribes or contradictory NPC states |
| Q-019 | Should fantasy be a fundamental musical law, rare supernatural activity, or remain absent? | Wizard DJs are an open possibility, not a selected species/class system |
| Q-020 | Accept the proposed 2.5D actor/wardrobe approach and controlled morph ranges? | A pipeline candidate; exact engine and asset counts remain open |
| Q-021 | What is the cash budget and human weekly time? | Timing was answered; resource capacity remains unresolved |
| Q-022 | How long should a first satisfying track take, and how long should ordinary gigs and battles last? | Necessary for the 10–15-hour non-composition campaign target and chapter lengths |
| Q-023 | Are solo gigs and contender events included within the two-battle monthly limit, and how much calendar time does each activity cost? | Required for a playable economy and time for relationships |
| Q-024 | What permanent musical catalogue, genre taxonomy, content quantities, and duplicate-exhaustion rule support the pack economy? | Seven or eight genres and 5/10/15 item sizes alone are insufficient for a production plan |
| Q-025 | What is the authored story's central situation and inciting incident? | Dark tone is now clearer; exact premise, cast, and arc remain Brandon's to direct |

Next interview should focus on the performance/gear offer, retained-song behaviour, fantasy extent, and missing budget/time. Q-013 is resolved. Remaining details can be resolved through a representative month on paper rather than another large questionnaire. Final GDD, feasibility report, scope, and roadmap are not yet ready to close.

## 12. Final interview — current authority

The creative director explicitly requested compilation into a final draft for continuing in a non-Work chat. This closes the present concept interview without pretending all implementation, balance and story decisions are complete.

### Selected additions and overrides

- Performance engagement is accepted. Musical contribution is **raw 50 + live effects 20 + transitions 10**, with the destination track prepared under the same event parameters. Together music still caps at 80; clothing and gear still bring the player maximum to 99.
- The ordinary final boss still requires 99. Therefore it requires all 50 raw, 20 effects, 10 transitions, 10 clothing and 9 gear points. Three scored gear slots remain an inferred count pending confirmation.
- Each campaign month contains four weeks. Song creation consumes a week. Major activity alternatives include a conventional 9–5 job minigame or fictional drug dealing for street gangs, with larger opportunities later in fame and capture/jail/reset risks. Other activity costs and event-slot counting remain open.
- **Exact save after each legend: on reset ALL campaign state returns to that point.** Campaign songs and later choices are lost. The player can choose differently during replay. The locked-choice journal and retained campaign-song proposals are superseded.
- A separate mixer provides creation outside campaign time using a sound collection spanning playthroughs. Mixer projects belong to that separate mode, not an automatically preserved failed-chapter song archive. Exact collection membership and campaign/mixer transfer restrictions remain implementation decisions.
- Sharing is not a focus and is placed at the very last priority.
- Fantasy is welcomed for the world theme. The proposed musical magic rule, species/class systems and prevalence remain unapproved details.
- Resources are AI tools and tokens; Claude is intended to review progress through GitHub. No paid asset/staff budget or reliable schedule is established.

### Current handoff files

The v1.0 package contains a concept brief, integrated GDD, technical feasibility report, current decision register, scope, roadmap and compact chat handoff. The consolidated draft and repository archive are authoritative over historical working sections. They distinguish binding decisions, targets, proposals and open implementation questions.

### Arithmetic and feasibility limits

- Raw music plus maximum clothing/gear is 69.
- With no live effects, the player maximum is 79, so legends at 85 require effects.
- With no transitions, the maximum is 89, so professional events at 90 require transitions.
- Only full completion of every contribution reaches the final 99.
- These are arithmetic checks, not proof of musical quality, balance, engine suitability or asset throughput.

Next work is specification of one playable month and a proof plan in the continuing conversation. Do not restart the initial genre interview or revive superseded rules. Production implementation remains unstarted and is not authorized merely by this documentation handoff.
