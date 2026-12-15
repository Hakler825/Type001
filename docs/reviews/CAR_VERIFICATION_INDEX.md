# Targeted Claude verification index
Baseline 9db6171ab9bdeb42c6fb7168b9802909f6ce88ec; review exact files at this revision, not entire repo. No closure requested without independent evidence.

- NC-01: .gitignore; Codex/owner fresh clone runs git check-ignore -v Builds/0.0.3/README.md (no output expected), Unity/Prototype002/Library/x and Unity/Prototype002/Temp/x (ignored expected). Capture command output and exit codes in evidence file; not run by GPT.
- NC-04: Unity/Prototype002/Assets/Type001/Tests/Edit/Edit.asmdef and Tests/Play/Play.asmdef (same Type001 prefix); Tests/Code Tests/0.0.2/Edit.xml and Play.xml.
- NC-07d: history/foundation-v1/README.md; verify linked historical commit contains review.
- NC-07e: Builds/0.0.1/Prototypes/README.md, Releases/README.md; Builds/0.0.1/Prototypes/Type001_0.0.1_Unity6.7LTS.unitypackage retains blob a9450a84795f36a08df8b72995cb37fd044d875b; the former duplicate is available at the AO-002 base revision 21e3264f6fd653a16bbcaec886fc0c6ac8b3cf5b for historical comparison; compare pre-correction history.
- NC-08–11: Lore/LORE_IDEAS.md, Lore/EXPANDED_IDEAS.md, docs/phase-1/GAME_DESIGN_DOCUMENT.md; check attribution and Concord, Year 214, locked terminal, freely programmable restricted, trash; distinguish historical/withdrawn/unapproved from active canon.

Claude recommends closure only after checks; owner accepts. GPT did not run local Git or Unity. NC-01 evidence outstanding.
