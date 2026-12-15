# Front end 001 — owner instruction, 2026-12-14

**Historical — superseded and unvalidated (owner direction 2026-12-15).** Retained for traceability; not the active development baseline. No further acceptance of 0.0.1 is planned unless the owner reopens it.


## Authority and scope

Brandon explicitly requested Unity implementation of the startup and first main menu in this conversation, initially confirmed Unity 6, then clarified **6.7 LTS** in the next message. The target is the **6000.7.x** Editor line; the exact installed patch is recorded at acceptance. This supersedes the prior Unity/Unreal evaluation direction and authorizes this bounded code increment. It does not authorize the entire campaign, a music editor, release or merging the pull request. The approved Foundation 2.0 mechanics remain binding.

| ID | Owner direction |
| --- | --- |
| FE-001 | All game code is for Unity; Unity 6.7 LTS is the initial target |
| FE-002 | Startup order: SinMage Studios logo, legal/use placeholder, cutscene placeholder, Type001 title with Press Enter, main menu |
| FE-003 | Leave legal wording and cutscene content for later; both placeholders are skippable |
| FE-004 | Main menu includes Options and The Creation Command; creation entry is visible and inactive for now |
| FE-005 | Implement Master, Treble, Bass and speaker balance L/R now |
| FE-006 | WASD and mouse are the primary controls; additional controls may follow |
| FE-007 | Develop one step at a time; backtrack and final menu/UI art follow a smooth functional menu |

Implementation choices: built-in UI Toolkit, provisional dark style, timed/skippable placeholder screens, PlayerPrefs for listening preferences, a quiet generated speaker-test signal, and first-order output EQ. These satisfy the requested frontend; the exact styling, timings and EQ tuning remain reviewable choices. The draft logo is generated imagery and is not a legal ownership or trademark clearance claim.

## The Creation Command — distinction to preserve

The music creator will be reachable through the main menu independently of launching or remaining inside a career session. Normal use draws on the musical material unlocked through career progression, consistent with the separate cross-career collection. A fully usable, fully unlocked **developer testing mode** is needed before attaching progression restrictions. Unlocking content is distinct from withholding basic editing controls.

Build and validate the music system incrementally: one genre and one sound at a time. Reuse a versioned project representation across campaign and standalone creation; catalogue additions need stable sound identifiers. No project schema, procedural generator, catalogue, test-unlock switch or career-collection transfer code is implemented or declared validated in this step. Precise collection membership, imports, revisions and restoration remain in the specification backlog. Sharing remains last priority.

The first implementation of creation must therefore separate three concerns: editor capability, available musical content, and the content source (career collection or developer catalogue). This is an architectural requirement for later work, not permission to build that editor in this PR.

## Design review passes

1. Scope: implementing creation alongside menus would prevent reviewing the requested first step. Retain an inert creation button and record its ownership contract now.
2. Input and integration: use UI Toolkit keyboard/pointer events instead of reading legacy Input Manager axes directly. Centralize WASD/focus handling and suppress duplicate native move events. Keep automatic scene creation inside an Editor command so importing the folder cannot replace project scenes.
3. Audio and persistence: a volume-only implementation would leave Bass/Treble decorative. Process real listening output with stable first-order shelves, smoothed values, L/R attenuation and output bounding. Keep these device preferences outside song and campaign data. A full AudioMixer/native plugin setup is a later alternative if measured needs warrant it.

## Acceptance checklist — Unity run still required

- Import into Unity 6.7 LTS, with and without the optional Input System package; no compile or import errors. Record actual Editor version and Active Input Handling.
- Generate/open the scene; observe the logo, both placeholders, title and main menu in order. Skip each placeholder using keyboard and mouse. No legal acceptance or unfinished video playback occurs.
- At the title, Enter advances exactly once. In Options, W/S selects controls, A/D adjusts sliders, Enter activates buttons and Esc returns. Mouse drag/click/scroll works. Disabled creation never activates.
- Test speaker output with headphones or stereo speakers: left → right → both. Listen to Master mute/unmute, bass/treble changes, balance extremes and smooth changes. Repeat while an optional backtrack plays.
- Stop/restart Play mode and restart the player: saved audio values restore. Defaults restores all values. Leaving Options stops the speaker test and resumes the backtrack.
- Check 1280×720, 1920×1080, 4:3 and ultrawide Game views for readable text and reachable controls; use the Options scroll view at small heights.
- Test a stereo desktop build, audio-device/sample-rate changes, idle audio callback load and rapid slider changes. Review peak limiting and EQ by ear. Native Unity DSP routing, UI focus and audio quality are not established by pure C# tests.
- Owner accepts the first step before creator implementation or final menu art begins.

## Handoff

Source/install instructions: [Unity README](../../Unity/README.md). Validation: [record](FRONT_END_001_VALIDATION.md). M0 stays approved; no musical/audio-proof milestone is marked passed. MDI scores remain at their prior baseline pending evidence review and category weighting. Future work must preserve fixed progression access, the 99 ceiling, exact severe rollback and the final-defeat ending exception.
