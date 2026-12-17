# Proposal — retro visual identity "mood pass" and performance mode (Owner and Admin, for GPT planning after 0.0.3)

**Status: PROPOSAL, planning only.** Not approved, not scheduled, not dispatched, no implementation authority, no progress credit (official weighted completion stays 0.40 %). Owner creative direction is REPORTED (chat, 2026-12-16 21:28 to 21:31 America/Toronto). Admin analysis is Claude's (read-only Project Administrator). The owner holds final creative authority; Brandon retains narrative and NPC authorship. Nothing here commits lore or story. Related ledger item: D-30 (ideas, not approvals). Suggested path: `docs/implementation/`.
**Timing note for the owner to confirm:** the owner said both "after the next test phase" and "after 0.0.3". Admin reading: implementation waits for 0.0.3 (0.0.3 is not reached); documentation-only work (style guide, sketches, specs) may start earlier if the owner wishes, because it touches no build.

## 1. Owner direction (REPORTED)
- **Style:** the look of old 8-bit to 32-bit era games (Mega Man and Sonic are the named love). GPT and Codex should lean their creative style that way inside Unity. The game is 2D, so no Blender or 3D tools are needed.
- **Moving background**, changing during testing, a better-looking placeholder. Picked at random from three moods: (1) a darker trippy quasar or space mood; (2) a darker-toned sunset with city lights just coming on, a basic 8-bit city; (3) a red lava lamp, trippy.
- **Little figure**, 8 to 16 bit, tiny, placed under the lane slides (A, S, D and the rest): a guy bumping to the music, yellow hoodie, blue baggy pants, black shoes, backwards hat, white/tan, who pushes a button on a laptop every 4 to 5 seconds.
- **Performance mode** (after 0.0.3): score-building instead of an opponent for non-battle play, and making money at a gig. The opponent-based 50/50 contest stays the battle format (accepted, G3 report). Combo and accuracy remain unapproved Codex suggestions. The rest of the test build stays as is.

## 2. Admin analysis
- **Fit.** The HUD draws on a 1280x720 virtual canvas. That is exactly 4x a 320x180 pixel grid, and 1920x1080 is exactly 6x, so grid-aligned pixel art scales crisply at both main sizes. Other aspects letterbox.
- **Techniques that suit the era (and are cheap):** limited palettes per scene; palette cycling for the quasar and lava lamp (rotate colours, do not move sprites); banded gradients with dithering for the sunset; parallax layers; background animation stepped at a low rate (for example 8 to 15 steps per second), which looks authentic and cuts cost and flash risk.
- **Sunset idea worth keeping:** windows light up gradually across the 90-second match, so the background doubles as a progress arc.
- **Architecture principle:** lanes only report hits and misses. Battle mode turns them into dominance; performance mode turns them into score and gig money. Slice 2's S lane (no battle effect) already follows this.
- **Rendering options for GPT and Codex to propose (Admin leans to A or B for a placeholder):** (A) code-drawn rectangles in `Panel.cs`, no assets; (B) a small runtime-generated point-filtered texture updated at the stepped rate, no assets; (C) authored sprite sheets, which need C3 (assets, held) authorization. Immediate-mode drawing cost at 144 FPS is NOT MEASURED; measure before choosing. No new packages.
- **IP rule:** take technique and mood from the era, not characters, sprites or level layouts from any existing game. All art is original.

## 3. Proposed work packages (for GPT to plan; each a separate owner dispatch)
| ID | Package | Output (planning first) |
|---|---|---|
| M-1 | Art-direction brief | Era rule (for example 8-bit pixel size with 16-bit palette discipline, owner picks), 320x180 grid and scaling, palette limits per scene, outline and shading rules, animation rates, original-design rule. |
| M-2 | Three mood backgrounds | Per-mood spec: palette, motion, step rate, depth layers. Random pick per match with a seed. A fixed or off setting for tests. Brightness and contrast ceiling behind the HUD. |
| M-3 | Tiny figure | 16x24-ish sprite spec under the lanes; palette; beat bob (a beat is about 0.47 s at 128 BPM); laptop tap every 4 to 5 s (randomised within that range); optional hit or miss reaction only if it never competes with the marker. |
| M-4 | Performance mode design | Document only at first: score from zero across A, S and eventually D; gig money; no battle dominance; economy tie-in (MDI-3-4). Numbers illustrative until the owner sets them. |
| M-5 | Acceptance and test plan | Fixed criteria before any run (section 5). |

## 4. Constraints and gates that still apply
- A visual change makes a new executable. G0 is the owner's physical decision on one exact hashed ZIP and is never inherited, so the mood pass becomes its own candidate after Slice 1's G0, not part of it.
- Current Codex allowlist forbids assets, textures, shaders and materials; C3 (identity, assets, Console) and ENG-003 are held; no new production packages; standing rule "no production coding until foundation approval" means each step needs a separate owner dispatch.
- Photosensitivity and readability limits stay: at most 3 flashes in any rolling second, no large-area high-contrast flashing, no flashing text, marker contrast at least 3:1 and feedback text at least 4.5:1, measured on the worst-case frame with the background present.
- Randomness must not break automated captures: tests need a fixed or off background.
- Evidence labels and privacy rules unchanged; no ZIP or audio committed.

## 5. Draft acceptance ideas (owner decides)
Worst-case-frame contrast and flash numbers from game-only captures; frame-time distributions no worse than the current baseline at 30, 60 and 144 FPS; deterministic test mode; all existing regression cases pass; no change to timing, judgement or scoring; owner PHYSICAL approval of the look on the exact ZIP.

## 6. Open questions for the owner
1. Era rule: pure 8-bit, or 8-bit pixel size with 16-bit palette discipline?
2. Is the figure the player character (the HUD says "Prism") or a placeholder? Is "white/tan" his skin tone?
3. Random mood per match only, or later tied to venues?
4. Should the background react to the music (for example slow pulses at the 128 BPM beat) within the flash limits?
5. Should the figure react to hits and misses, or only bob and tap?
6. Performance mode: which scoring and gig-money numbers, and when?

## 7. Asked of GPT
Draft M-1 and the specs for M-2 to M-5 as planning documents, add the idea-log entry, and propose work-order drafts for Claude's review. Do not dispatch anything. The owner decides scope, order and timing.

## 8. Non-claims
No implementation, art, test result, acceptance, G0, closure or progress credit. Rendering cost is not measured. Owner statements are REPORTED.

## GPT review acknowledgement — 2026-12-17

GPT reviewed this proposal on `main` at `0b993fc5c20b65951ec5e3bdd1d171e0d6758214` and recorded it as planning context for after a successful 0.0.3. The proposed mood pass covers original retro 2D visuals, three animated background moods, a small DJ figure and deterministic settings for tests. The proposed solo performance mode starts at zero and builds score and gig earnings separately from the accepted 50/50 opponent-based battle format. Creative details, scoring, payouts and acceptance criteria remain open.

This acknowledgement records the review. Implementation requires separate owner dispatch.
