# Type001 — Unity 6.7 LTS front end, increment 1

Current project: [0.0.2](../Builds/0.0.2/README.md). The historical section below applies only to 0.0.1.

**Historical — superseded and unvalidated (owner direction 2026-12-15).** Retained for traceability; not the active development baseline. No further acceptance of 0.0.1 is planned unless the owner reopens it.


The first authorized implementation is the startup sequence and menu. This is an importable source folder for an existing or new **Unity 6.7 LTS** project, not a finished game or a standalone executable. It uses built-in UI Toolkit and C#. The target Editor line is **6000.7.x**. It does not pin or install a different patch; record your exact installed 6000.7 patch during acceptance.

## Open it in Unity

1. Create or open a Unity 6.7 LTS project. A standard 2D or 3D template is sufficient; this menu needs no specific render pipeline.
2. Copy this directory's **Assets/Type001** folder into that project's **Assets** folder. Keep the accompanying `.meta` files. Alternatively, import [Type001_0.0.1_Unity6.7LTS.unitypackage](../Builds/0.0.1/Prototypes/Type001_0.0.1_Unity6.7LTS.unitypackage) through **Assets > Import Package > Custom Package**.
3. Wait for compilation. Choose **Type001 > Create or Open Startup Scene**, then press **Play** and focus the Game view.

The setup command creates an empty startup scene, camera, single audio listener with output processing, and UI Document. It does not overwrite an existing startup scene or modify other project scenes. The scene and its Panel Settings are created under `Assets/Type001/FrontEnd/Generated`.

To build a desktop player, choose **Type001 > Add Startup Scene to Build List** and confirm that your active Unity 6.7 LTS Build Profile uses that scene list. Use stereo output for the L/R speaker test. Record the exact installed Editor version when performing acceptance tests.

## Included behavior

SinMage Studios logo → copyright/use placeholder → opening-cutscene placeholder → **Type001 / Press Enter** → main menu.

The splash lasts 2.2 seconds. Each placeholder lasts 1.2 seconds. Enter, Space, Esc or the visible button skips the current timed screen. The title waits for Enter or a click. These are explicitly placeholders: there are no legal terms, acceptance checkbox, license grant, finished cutscene or video player.

The main menu has **Options** and the disabled **The Creation Command** button. Creation has no click callback, scene, generator or unlock implementation in this increment.

| Control | Behavior |
| --- | --- |
| W / S | Move between available controls |
| A / D | Adjust the focused audio slider |
| Enter / Space | Activate the focused button; Enter opens the title |
| Esc | Skip a timed placeholder or return from Options |
| Mouse | Click buttons, drag sliders, scroll Options |
| Arrow keys / Tab | Additional navigation, preserving WASD as the primary keyboard scheme |

## Audio options

| Slider | Range | Default |
| --- | --- | --- |
| Master | 0–100% | 80% |
| Treble | −12 to +12 dB, first-order high shelf at 4 kHz | 0 dB |
| Bass | −12 to +12 dB, first-order low shelf at 200 Hz | 0 dB |
| Speaker balance L / R | Full left to full right | Center |

These controls process the listener output, including the test sound and optional soundtrack. They do not edit source clips, song projects, exports or scoring data. Center balance leaves both front stereo channels unchanged; moving toward L attenuates R and vice versa. Mono output remains audible and cannot demonstrate stereo separation. In surround configurations, balance adjusts front L/R only; use stereo for this first acceptance run.

Settings change immediately with a 15 ms smoothing time constant. Boosted output has a soft ceiling above 0.9 amplitude; EQ is listening coloration, not a mastering tool. No file access, Unity API calls, heap allocation or lock occurs inside the audio callback. Preferences are stored under versioned PlayerPrefs keys on Back, application pause/quit, and component destruction. They are separate from future career saves.

**Test audio** plays low/mid/high sine tones through left, right, then both speakers. It pauses the optional backtrack and resumes it on completion or when leaving Options. **Restore defaults** resets all four settings.

## Add the owner's backtrack later

Import an exported WAV or OGG as an AudioClip. Open the generated scene, select **Main Camera**, and assign the clip to **Audio Output Controller > Menu Backtrack**. It loops through startup/menu screens and passes through the same output controls. No FL Studio software, project file or stock sound library is included. A seamless loop depends on the supplied audio export and needs listening validation.

## Project boundaries and next step

See [the front-end specification](../docs/implementation/FRONT_END_001.md) for authorization, creator ownership, acceptance checks and outstanding work. Runtime UI is C#, `Resources/Type001FrontEnd.uss` is the provisional style, and the splash PNG is a generated draft logo. Final menu/UI artwork and soundtrack follow owner review.

Open **Window > General > Test Runner > EditMode** to run `SinMage.Type001.FrontEnd.Tests` when Unity Test Framework is available. If it is not installed, add **Test Framework** through Package Manager. The test assembly is gated by `UNITY_INCLUDE_TESTS` so production runtime assemblies do not depend on NUnit. See [validation](../docs/implementation/FRONT_END_001_VALIDATION.md) for what actually ran outside Unity and what remains unverified.

## 0.0.2 checkpoint — 2026-12-15
[Retrospective](../Builds/0.0.2/Notes/RETROSPECTIVE.md) and [owner playtest](../Tests/Dev%20Tests/BUILD_002_OWNER.md) record actual prototype progress and limitations. [0.0.3 proposal](../docs/implementation/BATTLE_003_PROPOSAL.md) is not execution authorization. Production foundation and MDI unchanged.

## C1 checkpoint — 2026-12-15
Merged fix-only implementation; 13 distinct automated passes in public XML, first-commit compilation variance pending review. Owner physical playtest and G0 pending; standalone launch not verified. No 0.0.3, presentation, C2/C3 or ENG-003 authorization. [C1 review](../docs/reviews/ENG-021-C1_GPT_REVIEW_2026-12-15.md); [C1 evidence](../Tests/Code%20Tests/ENG-021-C1/README.md). MDI 0.2% unchanged.
