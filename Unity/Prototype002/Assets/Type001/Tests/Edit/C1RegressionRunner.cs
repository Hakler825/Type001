using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace Type001.Tests
{
    // Opt-in Editor test driver. Only accepts these test selections in an ignored folder.
    [InitializeOnLoad]
    static class C1RegressionRunner
    {
        const string Folder = "TestResults/C1/";
        const string Request = Folder + "request.txt";
        const string Active = "Type001.C1.Run";
        static C1RegressionRunner()
        {
            TestRunnerApi.RegisterTestCallback(new Results());
            EditorApplication.update += Check;
        }

        static void Check()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating ||
                EditorApplication.isPlayingOrWillChangePlaymode ||
                SessionState.GetString(Active, "") != "" || !File.Exists(Request)) return;
            var name = File.ReadAllText(Request).Trim();
            if (name != "miss" && name != "full" && name != "edit" && name != "presentation" && name != "legacy") return;
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.isDirty) return;
            var filter = new Filter {
                testMode = name == "edit" ? TestMode.EditMode : TestMode.PlayMode,
                assemblyNames = new[] { name == "edit" ? "Type001.Edit" : "Type001.Play" }
            };
            if (name == "presentation")
                filter.testNames = new[] { "Type001.Tests.PresentationTests.FinalHit30",
                    "Type001.Tests.PresentationTests.FinalMiss60",
                    "Type001.Tests.PresentationTests.HighRate144",
                    "Type001.Tests.PresentationTests.DurationOverride",
                    "Type001.Tests.PresentationTests.EscapeEarly",
                    "Type001.Tests.PresentationTests.EscapeNear",
                    "Type001.Tests.PresentationTests.EscapeEdge",
                    "Type001.Tests.PresentationTests.EscapeResult",
                    "Type001.Tests.PresentationTests.NoEscapeRetry" };
            if (name == "legacy")
                filter.testNames = new[] { "Type001.Tests.MissTraversalTests.Miss30",
                    "Type001.Tests.MissTraversalTests.Miss60",
                    "Type001.Tests.MissTraversalTests.Miss144",
                    "Type001.Tests.MissTraversalTests.TerminalMiss",
                    "Type001.Tests.PlaybackTests.FullTimeline",
                    "Type001.Tests.PlaybackTests.Walkthrough",
                    "Type001.Tests.SceneTests.ScheduledPairAndReset" };
            if (name == "miss")
                filter.testNames = new[] {
                    "Type001.Tests.MissTraversalTests.Miss30",
                    "Type001.Tests.MissTraversalTests.Miss60",
                    "Type001.Tests.MissTraversalTests.Miss144"
                };
            string id = name + "-" + System.DateTime.UtcNow.Ticks;
            File.Move(Request, Folder + id + ".request");
            SessionState.SetString(Active, id);
            try { ScriptableObject.CreateInstance<TestRunnerApi>().Execute(new ExecutionSettings(filter)); }
            catch { SessionState.EraseString(Active); throw; }
        }

        sealed class Results : ICallbacks
        {
            public void RunStarted(ITestAdaptor test) { }
            public void TestStarted(ITestAdaptor test) { }
            public void TestFinished(ITestResultAdaptor result) { }
            public void RunFinished(ITestResultAdaptor result)
            {
                var id = SessionState.GetString(Active, "");
                if (id.Length == 0) return;
                SessionState.EraseString(Active);
                TestRunnerApi.SaveResultToFile(result, Path.GetFullPath(Folder + id + ".xml"));
            }
        }
    }
}