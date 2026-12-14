# Portable core checks

With the .NET 8 SDK, run `dotnet test Tools/FrontEndChecks/FrontEndChecks.csproj` from the repository root. This compiles the actual engine-independent C# source and the same NUnit tests offered in Unity's EditMode runner.

These checks exercise startup state transitions, settings validation and DSP sample processing. They do not reference UnityEngine, compile the Unity-specific UI/Editor scripts, test native DSP routing, play sound, or replace Unity import/Play mode/desktop acceptance. Unity users do not need .NET 8 separately to use the front end.
