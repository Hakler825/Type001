# Codex / Unity MCP validation — 2026-12-14

Scope: disposable Type001_MCP_Test only; GPT specified tests, owner operated local environment, Codex executed and reported results. This is a consolidated record of supplied reports, not an independent rerun by GPT. No production acceptance or MDI credit.

| ID | Milestone | Result |
|---|---|---|
| T01 | Dependencies | PASS |
| T02 | Editor compilation | PASS |
| T03 | Local server | PASS |
| T04 | Read-only communication | PASS |
| T05 | Native desktop integration | PASS |
| T06 | Scene modification | PASS |
| T07 | Persistent C# and runtime | PASS |
| T08 | Automated test suite | NOT RUN |
| T09 | Claude integration | Outside Codex scope; pending |

## T01–T05: setup and connection
Unity 6.7 LTS 6000.7.0f1; Visual Studio 2026; Git 2.56.1.windows.2; Git LFS 3.8.1; Python 3.12.10; UV 0.13.15; MCP for Unity 10.3.0. Initial application-control block on Mono.Cecil.Rocks resolved by owner; exact security change not verified. Git discovery and Python alias issues resolved. Local HTTP endpoint 127.0.0.1:8080/mcp; health HTTP 200, one editor. Initial restricted localhost timeout resolved with network approval. Initial direct protocol test found 49 tools, SampleScene with Main Camera and Global Light 2D, zero errors/warnings. Native registration initially appeared missing in active chat; subsequent inspection found existing unityMCP entry in config.toml, no changes required. Separate native session used temporary runtime storage and process-scoped endpoint override because runtime database access was denied. Unrecognized rmcp_client setting left untouched. After desktop refresh, native tools worked directly without HTTP workarounds, CLI, temporary runtime or overrides. Final discovery: 49 tools, 19 resources, 6 resource templates, 10 groups, 36 overlapping custom tools. Native manage_scene get_active/get_hierarchy and read_console returned expected scene and zero errors/warnings. Read-only phases did not modify project, configuration or security settings.

## T06: controlled scene modification
Created MCP_Validation_001 with orthographic camera, dark blue #091733 background, Canvas, heading Type001 — MCP Integration Test and three 240×240 UI squares: GPT #31DBB0, Codex #5DA0FF, Claude #FF8F63, centers -372/0/372 at y=-25. Saved, entered Play Mode, verified properties, captured 880×377 Game view, exited cleanly. Generated Assets/Scenes/MCP_Validation_001.unity and .meta; Captures/T06_MCP_Validation_001_1797302221150.png (reported local file, not supplied or archived). SampleScene dependency hash unchanged d6e6722c3fb4dd93caefe5c21c47a1b5. Native manage_scene, manage_asset, execute_code, manage_editor, manage_camera, read_console. No new packages, scripts or build settings changes; zero errors/warnings.

## T07: persistent C# and runtime
Created Assets/MCPValidationController.cs and .meta, Assets/Scenes/MCP_Validation_002.unity and .meta. Compiled class resolved as MonoBehaviour, domain reload completed, attached to Rotating Square; serialized speed 90 degrees/s, frame-rate-independent rotation, status UI and Spacebar toggle. Runtime samples: frame 51 0.164s 16.55°; frame 75 0.214s 21.05°; frames 2953/2976/5537 at 4.975/5.027/8.939s all 57.49° paused; frames 5632/5659 at 9.090/9.136s 61.67°/65.84° rotating. Approximately 90°/s measured initially. Input System QueueStateEvent simulated press/release through normal handler; physical keyboard not tested. Reopened scene in same editor session; attachment, 90 speed, label reference, 245×245 square and initial 0° persisted. SampleScene hash unchanged as above; MCP_Validation_001 hash unchanged e9d7c457d98620cebcd3aa6eb217e24c. Temporarily enabled Application.runInBackground during Play Mode, restored false and verified. No screenshot, full editor restart or interactive Inspector editing tested. Native create_script, manage_scene, execute_code, manage_editor, read_console. Final editor stopped, saved, zero errors/warnings; no new packages or persistent settings changes.

## Conclusion and boundaries
Codex MCP connectivity, scene creation, persistent scripting, compilation, runtime behavior and same-session persistence passed reported checks. T01–T07 complete (7/9 overall checklist); automated test runner and Claude integration remain unverified. Main Type001 repository was untouched during local tests. No production front-end acceptance, engine commitment, game implementation authorization or MDI change follows. Raw local assets, screenshot and logs were not supplied to GPT; this record summarizes owner-relayed Codex reports. Python available for future engine-independent experiments, not a tested game subsystem.
