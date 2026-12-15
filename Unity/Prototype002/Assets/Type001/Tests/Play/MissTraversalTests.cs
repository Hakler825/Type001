using NUnit.Framework;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Type001.Tests
{
    public class MissTraversalTests
    {
        Keyboard keys;
        int originalRate, originalSync;
        bool background;
        InputSettings.BackgroundBehavior inputPolicy;
#if UNITY_EDITOR
        InputSettings.EditorInputBehaviorInPlayMode routing;
#endif
        const string Folder = "TestResults/C1/";

        [SetUp]
        public void Setup()
        {
            originalRate = Application.targetFrameRate;
            originalSync = QualitySettings.vSyncCount;
            background = Application.runInBackground;
            Application.runInBackground = true;
            var settings = InputSystem.settings;
            inputPolicy = settings.backgroundBehavior;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            routing = settings.editorInputBehaviorInPlayMode;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            foreach (var w in Resources.FindObjectsOfTypeAll<UnityEditor.EditorWindow>())
                if (w.GetType().Name == "GameView") { w.Focus(); break; }
#endif
            keys = InputSystem.AddDevice<Keyboard>();
            Directory.CreateDirectory(Folder);
        }

        [TearDown]
        public void Restore()
        {
            InputSystem.RemoveDevice(keys);
            InputSystem.settings.backgroundBehavior = inputPolicy;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = routing;
#endif
            QualitySettings.vSyncCount = originalSync;
            Application.targetFrameRate = originalRate;
            Application.runInBackground = background;
        }

        [UnityTest] public IEnumerator Miss30() => Observe(30, false);
        [UnityTest] public IEnumerator Miss60() => Observe(60, false);
        [UnityTest] public IEnumerator Miss144() => Observe(144, false);
        [UnityTest] public IEnumerator TerminalMiss() => Observe(60, true);

        IEnumerator Observe(int fps, bool terminal)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = fps;
            yield return SceneManager.LoadSceneAsync("TestingBattle");
            yield return null;
            var stage = Object.FindAnyObjectByType<Stage>();
            var match = stage.Match;
            int index = terminal ? 4 : 0;
            double target = match.rules.At(index);
            double expiry = target + .15;
            string tag = terminal ? "Terminal" : "Miss" + fps;
            string path = Folder + tag;
            var trace = new StringBuilder("frame,elapsed,deck,index,player,outcome,x,key\n");
            while (stage.Audio.Time < target - 1.5) yield return null;
            Assert.AreEqual(index, match.Index);
            Assert.AreEqual(terminal ? 10 : 50, match.Player);
            double start = Time.realtimeSinceStartupAsDouble;
            double first = stage.Audio.Time;
            int frame = Time.frameCount, screenshots = 0, input = 0;
            bool edge = false, reset = false, reversed = false, passed = false, expired = false;
            bool sawKey = false, jumped = false;
            float last = -1;
            double edgeTime = -1, resetTime = -1;
            // Independent wall time only limits observation. No audio/time manipulation.
            while (true)
            {
                double t = stage.Audio.Time;
                double elapsed = Time.realtimeSinceStartupAsDouble - start + first - target;
                if (elapsed > 2.6) break;
                float x = stage.MeterX;
                bool down = keys.aKey.isPressed;
                sawKey |= down;
                trace.AppendLine(System.FormattableString.Invariant(
                    $"{Time.frameCount},{elapsed:F5},{t:F5},{match.Index},{match.Player},{match.Outcome},{x:F3},{down}"));
                if (match.Index == index && t < expiry - .025)
                    Assert.AreEqual(terminal ? 10 : 50, match.Player);
                if (match.Index > index)
                {
                    Assert.GreaterOrEqual(t, expiry);
                    Assert.AreEqual(index + 1, match.Index);
                    Assert.AreEqual(terminal ? 0 : 40, match.Player);
                    Assert.AreEqual(terminal ? Result.Defeat : Result.Playing, match.Outcome);
                    Assert.IsFalse(match.Hit);
                    expired = true;
                    jumped |= stage.Audio.Start == -100;
                    // Late, held and repeated A, plus menu confirmation during terminal lock.
                    if (input == 0 || input == 6)
                    {
                        keys.MakeCurrent();
                        InputSystem.QueueStateEvent(keys, terminal ?
                            new KeyboardState(Key.A, Key.Enter) : new KeyboardState(Key.A));
                    }
                    if (input == 4 || input == 8)
                        InputSystem.QueueStateEvent(keys, new KeyboardState());
                    input++;
                    if (!reset && x > 700 && x < 1140) passed = true;
                    if (!edge && x >= 1139.99f) { edge = true; edgeTime = elapsed; }
                    if (!reset && (x < last - .1f || x < 0))
                    {
                        reversed = !edge;
                        reset = true;
                        resetTime = elapsed;
                    }
                }
                last = x;
                if ((fps == 30 || terminal) && elapsed >= -.45 && elapsed < 2.24)
                {
                    ScreenCapture.CaptureScreenshot(Path.GetFullPath(path + "-" + Time.frameCount + ".png"));
                    screenshots++;
                }
                yield return null;
                Assert.IsTrue(stage != null, "Input navigated during defeat traversal");
            }
            File.WriteAllText(path + ".csv", trace.ToString());
            double achieved = (Time.frameCount - frame) / (Time.realtimeSinceStartupAsDouble - start);
            Debug.Log(System.FormattableString.Invariant(
                $"SIMULATED-INPUT {tag} target={fps} configured={Application.targetFrameRate} vsync={QualitySettings.vSyncCount} achieved={achieved:F2} expired={expired} lateKey={sawKey} past={passed} edge={edgeTime:F3} reset={resetTime:F3} jump={jumped} captures={screenshots}"));
            Assert.IsTrue(expired && sawKey, "Missing expiry or late input");
            Assert.IsTrue(passed && edge && reset && !reversed,
                "NC-13: missed marker reset before completing the right-hand traversal");
            Assert.That(edgeTime, Is.InRange(1.78, 2.15));
            Assert.Greater(resetTime, edgeTime);
            if (terminal) { Assert.IsTrue(jumped); Assert.Less(stage.MeterX, 0); }
        }
    }
}