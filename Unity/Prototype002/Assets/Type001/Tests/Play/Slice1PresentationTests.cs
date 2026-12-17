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
    public class Slice1PresentationTests
    {
        Keyboard keys;
        int originalRate, originalSync;
        bool background;
        InputSettings.BackgroundBehavior inputPolicy;
#if UNITY_EDITOR
        InputSettings.EditorInputBehaviorInPlayMode routing;
#endif
        const string Folder = "TestResults/ENG025/A/";

        readonly System.Diagnostics.Stopwatch runTime = new System.Diagnostics.Stopwatch();
        int remainingFrames;

        bool Waiting(bool condition, [System.Runtime.CompilerServices.CallerLineNumber] int line = 0)
        {
            if (condition && (--remainingFrames < 0 || runTime.Elapsed.TotalSeconds > 115))
                Assert.Fail($"PlayMode wait exceeded the case budget at line {line}");
            return condition;
        }

        [SetUp]
        public void Setup()
        {
            runTime.Restart();
            remainingFrames = 60000;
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
            QualitySettings.vSyncCount = 0;
            mouse = InputSystem.AddDevice<Mouse>();
        }

        [TearDown]
        public void Restore()
        {
            SceneManager.sceneLoaded -= Loaded;
            InputSystem.RemoveDevice(mouse);
            InputSystem.RemoveDevice(keys);
            InputSystem.settings.backgroundBehavior = inputPolicy;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = routing;
#endif
            QualitySettings.vSyncCount = originalSync;
            Application.targetFrameRate = originalRate;
            Application.runInBackground = background;
        }

        Mouse mouse;
        int menus, fights;
        void Loaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "MainMenu") menus++;
            if (scene.name == "TestingBattle") fights++;
        }
        static Stage Current => Object.FindAnyObjectByType<Stage>();
        readonly System.Reflection.PropertyInfo Flash = typeof(Stage).GetProperty("Flashing");
        readonly System.Reflection.FieldInfo Duration = typeof(Stage).GetField("flashDuration",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        bool Active(Stage st) => Flash != null && (bool)Flash.GetValue(st);
        void Input(params Key[] buttons)
        {
            keys.MakeCurrent();
            InputSystem.QueueStateEvent(keys, new KeyboardState(buttons));
        }
        static void Shot(string name)
        {
            ScreenCapture.CaptureScreenshot(Path.GetFullPath(Folder + name + ".png"));
        }
        void Sample(StringBuilder log, Stage st, double? time = null, float? position = null)
        {
            var m = st.Match;
            log.AppendLine(System.FormattableString.Invariant(
                $"{Time.frameCount},{Time.unscaledTimeAsDouble:F7},{(time ?? st.Audio.Time):F7},{m.Index},{m.Hit},{m.Player},{m.Outcome},{m.LastChange:F7},{(position ?? st.MeterX):F3},{Active(st)},{Time.unscaledDeltaTime:F7}"));
        }
        static StringBuilder Trace() => new StringBuilder("frame,clock,dsp,index,hit,player,outcome,resolved,x,flash,unscaledDeltaTime\n");

        // Resolved markers run on the stored traversal time. Unresolved markers
        // and cues read the live DSP clock. Reject torn samples within this frame.
        readonly System.Reflection.PropertyInfo MeterClock = typeof(Stage).GetProperty(
            "MeterTime", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        readonly System.Reflection.PropertyInfo Traversal = typeof(Stage).GetProperty(
            "Traversing", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

        (double time, float x, string cue, string hint, string label, bool travelling) Snapshot(Stage st)
        {
            bool travelling = (bool)Traversal.GetValue(st);
            for (int attempt = 0; attempt < 8; attempt++)
            {
                double time = (double)MeterClock.GetValue(st);
                float x = st.MeterX;
                string cue = st.Cue, hint = st.IdleHint, label = st.ResultLabel;
                // The second read only validates stability. It never drives an expectation.
                if (travelling || time == st.Audio.Time)
                    return (time, x, cue, hint, label, travelling);
            }
            throw new AssertionException("DSP changed during eight consecutive frame samples");
        }

        IEnumerator Load(int fps)
        {
            Application.targetFrameRate = fps;
            yield return SceneManager.LoadSceneAsync("TestingBattle");
            yield return null;
            var r = Current.rules;
            Assert.AreEqual(128, r.bpm);
            Assert.AreEqual(.3, r.window);
            Assert.AreEqual(1.875, r.Travel);
            Assert.AreEqual(1.875, r.Lead);
            Assert.AreEqual(12, r.beats.Length);
            Assert.AreEqual(86.25, r.At(11));
        }

        [UnityTest] public IEnumerator P01_Early30() => Pulse(30, false);
        [UnityTest] public IEnumerator P01_Early60() => Pulse(60, false);
        [UnityTest] public IEnumerator P01_Early144() => Pulse(144, false);
        [UnityTest] public IEnumerator P02_Hit() => Pulse(60, true);

        // Advance the traced iterator here so an assertion in MoveNext also flushes the CSV.
        IEnumerator Traced(string tag, System.Func<StringBuilder, IEnumerator> create)
        {
            var log = Trace();
            try
            {
                var run = create(log);
                int remaining = 60000;
                while (run.MoveNext())
                {
                    if (--remaining < 0) Assert.Fail("Trace exceeded the case frame budget");
                    yield return run.Current;
                }
            }
            finally
            {
                File.WriteAllText(Folder + tag + ".csv", log.ToString());
            }
        }

        IEnumerator Pulse(int fps, bool hit) =>
            Traced((hit ? "hit" : "early") + fps, log => Pulse(fps, hit, log));

        IEnumerator Pulse(int fps, bool hit, StringBuilder trace)
        {
            yield return Load(fps);
            var st = Current;
            var m = st.Match;
            string tag = (hit ? "hit" : "early") + fps;
            while (Waiting(st.Audio.Time < (hit ? 7.45 : 5.8))) yield return null;
            var before = Snapshot(st);
            float x = before.x;
            double press = before.time;
            Input(Key.A);
            yield return null;
            Input();
            Sample(trace,st);
            Shot(tag);
            Assert.AreEqual(1, m.Index, "First approach press did not commit");
            Assert.AreEqual(hit, m.Hit);
            Assert.AreEqual(hit ? 55 : 40, m.Player);
            Assert.That(m.LastChange, Is.InRange(press, st.Audio.Time + .005));
            Assert.AreEqual(hit ? "HIT   +5" : "MISS   -10", st.ResultLabel);
            Assert.IsTrue(st.Flashing);
            double start = Time.unscaledTimeAsDouble, prev = start, off = -1, label = -1;
            int first = Time.frameCount;
            bool edge = false, reset = false;
            while (Waiting(true))
            {
                var frame = Snapshot(st);
                if (frame.time >= 9.65) break;
                Sample(trace,st,frame.time,frame.x);
                double now = Time.unscaledTimeAsDouble;
                if (!st.Flashing && off < 0)
                {
                    off = now - start;
                    Assert.That(off, Is.InRange(.145, .155 + now - prev));
                }
                if (off >= 0) Assert.IsFalse(st.Flashing);
                if (frame.label == "" && label < 0)
                {
                    label = frame.time - m.LastChange;
                    Assert.That(label, Is.InRange(1.445, 1.455 + now - prev));
                }
                if (!edge)
                {
                    Assert.IsEmpty(frame.hint);
                    Assert.GreaterOrEqual(frame.x, x);
                    float expected = Mathf.Clamp(640 + (float)(frame.time - 7.5) * 128 / 60 * 125, 140, 1140);
                    Assert.AreEqual(expected, frame.x, 1.5f);
                }
                else if (frame.x == 140) reset = true;
                edge |= frame.x >= 1140;
                x = frame.x;
                prev = now;
                yield return null;
            }
            Debug.Log($"SIMULATED-INPUT {tag} fps={(Time.frameCount-first)/(Time.unscaledTimeAsDouble-start):F2} pulse={off:F6} label={label:F6}");
            Assert.IsTrue(edge && reset && off > 0 && label > 0);
        }

        [UnityTest, Timeout(125000)] public IEnumerator P03_Cues() => Seam("cue");
        [UnityTest, Timeout(125000)] public IEnumerator P05_PriorHit() => Seam("hit");
        [UnityTest, Timeout(125000)] public IEnumerator P05_PriorEarly() => Seam("early");
        [UnityTest, Timeout(125000)] public IEnumerator P05_PriorExpiry() => Seam("expiry");

        IEnumerator Seam(string mode) =>
            Traced("seam-" + mode, log => Seam(mode, log));

        IEnumerator Seam(string mode, StringBuilder log)
        {
            yield return Load(60);
            var st = Current;
            var m = st.Match;
            int pressed = -1, resets = 0, index = 0;
            bool clear = false, edge = false, sawOpen = false, final = false;
            float previous = 140;
            double last = -1, earlyPress = -1;
            int checkedFrames = 0, left = 0, right = 0;
            const double finalBoundary = 88.125;
            int firstBoundaryFrame = -1;
            while (Waiting(m.Outcome == Result.Playing))
            {
                var frame = Snapshot(st);
                double t = frame.time;
                Sample(log, st, t, frame.x);
                bool open = m.Open(t);
                if (earlyPress >= 0)
                {
                    Assert.AreEqual(11, m.Index, "Drop 11 must commit on the early press frame");
                    Assert.IsFalse(m.Hit);
                    Assert.AreEqual(90, m.Player);
                    Assert.That(m.LastChange, Is.InRange(earlyPress, earlyPress + Time.unscaledDeltaTime + .005));
                    Assert.Less(m.LastChange, 82.5 - m.rules.window / 2);
                    Assert.AreEqual("MISS   -10", frame.label);
                    Assert.IsTrue(st.Flashing);
                    earlyPress = -1;
                }
                // A committed marker must finish its journey without reopening the drop.
                bool inside = !frame.travelling && frame.x >= 600f && frame.x <= 680f;
                if (inside != open)
                    Assert.Fail($"Zone/Open mismatch frame={Time.frameCount} time={t:R} x={frame.x:R} index={m.Index} open={open}");
                checkedFrames++;
                if (inside && frame.x < 640) left++;
                if (inside && frame.x > 640) right++;
                if (clear) { Input(); clear = false; }
                if (mode == "cue")
                {
                    StringAssert.DoesNotContain("NEXT DROP", frame.cue);
                    Assert.AreEqual(open, frame.cue == "PRESS  A");
                    sawOpen |= open;
                    if (m.Index == 12) { Assert.AreEqual("FINAL BARS", frame.cue); final = true; }
                    if (m.Index > 0 && t < m.rules.At(m.Index - 1) + 1.875)
                        Assert.IsEmpty(frame.hint);
                }
                if (m.Index != index)
                {
                    Assert.AreEqual(++index, m.Index);
                    Assert.AreEqual(index != 11 || mode == "hit" || mode == "cue", m.Hit);
                }
                if (m.Index < 12 && pressed != m.Index && !(m.Index == 10 && mode == "expiry") &&
                    t >= m.Next - (m.Index == 10 && mode == "early" ? 1.75 : .055))
                {
                    if (mode == "early" && m.Index == 10)
                    {
                        Assert.That(t, Is.InRange(80.625, 82.3));
                        earlyPress = t;
                    }
                    pressed = m.Index;
                    Input(Key.A);
                    clear = true;
                }
                if (t >= 80)
                {
                    if (t >= finalBoundary && firstBoundaryFrame < 0)
                        firstBoundaryFrame = Time.frameCount;
                    if (frame.x < previous - 1)
                    {
                        double boundary = resets == 0 ? 84.375 : finalBoundary;
                        if (resets == 0) Assert.LessOrEqual(last, boundary + .005);
                        else
                        {
                            Assert.GreaterOrEqual(firstBoundaryFrame, 0);
                            Assert.LessOrEqual(Time.frameCount, firstBoundaryFrame + 1);
                        }
                        Assert.GreaterOrEqual(t, boundary - .005);
                        Assert.Greater(previous, 1080);
                        Assert.Less(frame.x, 200);
                        resets++;
                    }
                    if (last < 84.375 && t >= 84.375) Assert.AreEqual(1, resets);
                    if (t >= finalBoundary && frame.x >= 1140) edge = true;
                    // Adjacent frames can share a DSP timestamp. Check the deadline
                    // after detecting a reset so the following frame is inclusive.
                    if (firstBoundaryFrame >= 0 && resets < 2)
                        Assert.Less(Time.frameCount, firstBoundaryFrame + 1,
                            "Final marker did not reset by the frame following the boundary");
                    previous = frame.x;
                    last = t;
                }
                yield return null;
            }
            Debug.Log($"SIMULATED-INPUT zone mode={mode} frames={checkedFrames} left={left} right={right}");
            Assert.Greater(left, 0);
            if (mode == "expiry") Assert.Greater(right, 0, "No right-half samples during unplayed drop");
            Assert.AreEqual(2, resets);
            Assert.IsTrue(edge);
            Assert.AreEqual(12, index);
            Assert.AreEqual(Result.Victory, m.Outcome);
            if (mode == "cue") Assert.IsTrue(sawOpen && final);
        }

        [UnityTest, Timeout(65000)] public IEnumerator P06_HeldReload()
        {
            yield return Load(60);
            var old = Current;
            var options = old.Audio.options;
            old.Match.Update(40, false);
            old.Audio.Fade();
            Input(Key.A, Key.Enter);
            yield return null;
            Input(Key.A);
            yield return new WaitForSecondsRealtime(1);
            var st = Current;
            Assert.IsTrue(st != old);
            Assert.AreEqual(2, Object.FindObjectsByType<Channel>().Length);
            for (int i=0; i<4; i++) Assert.AreEqual(options[i], st.Audio.options[i]);
            while (Waiting(st.Audio.Time < 6)) yield return null;
            Assert.AreEqual(0, st.Match.Index);
            Input();
            yield return null;
            while (Waiting(st.Audio.Time < 7.45)) yield return null;
            Input(Key.A);
            yield return null;
            Assert.AreEqual(55, st.Match.Player);
            Input(Key.Escape, Key.A);
            yield return null;
            Input(Key.A);
            yield return new WaitForSecondsRealtime(.75f);
            Assert.IsNull(Current.Match);
            Input(Key.Enter, Key.A);
            yield return null;
            Input(Key.A);
            yield return new WaitForSecondsRealtime(1);
            st = Current;
            while (Waiting(st.Audio.Time < 6)) yield return null;
            Assert.AreEqual(0, st.Match.Index);
            Assert.IsTrue(keys.aKey.isPressed);
            Input();
            yield return null;
        }

        [UnityTest] public IEnumerator P07_Layout()
        {
            yield return Load(60);
            var st = Current;
            Debug.Log($"AUTOMATED GameView {Screen.width}x{Screen.height} scale={st.Scale} offset={st.Offset}");
            Assert.Greater(st.Scale, 0);
            Assert.GreaterOrEqual(st.Offset.x, -.01f);
            Assert.GreaterOrEqual(st.Offset.y, -.01f);
            Assert.LessOrEqual(st.Row(1).yMax, 666);
            Shot("layout");
            yield return null;
        }

        [UnityTest, Timeout(80000)] public IEnumerator P04_EscapeEarly() => Terminal("early");
        [UnityTest, Timeout(80000)] public IEnumerator P04_EscapeNear() => Terminal("near");
        [UnityTest, Timeout(80000)] public IEnumerator P04_EscapeEdge() => Terminal("edge");
        [UnityTest, Timeout(80000)] public IEnumerator P04_EscapeResult() => Terminal("result");
        [UnityTest, Timeout(80000)] public IEnumerator P04_NoEscapeRetry() => Terminal("retry");

        IEnumerator Terminal(string tag) =>
            Traced(tag, log => Terminal(tag, log));

        IEnumerator Terminal(string tag, StringBuilder log)
        {
            Application.targetFrameRate = 60;
            yield return SceneManager.LoadSceneAsync("TestingBattle");
            yield return null;
            var st = Current;
            var m = st.Match;
            int[] prefs = new int[4];
            for (int i=0;i<4;i++) prefs[i]=st.Audio.options[i];
            menus = fights = 0;
            SceneManager.sceneLoaded += Loaded;
            for (int i=0;i<5;i++)
            {
                if (i == 4)
                {
                    while (Waiting(st.Audio.Time < 35.625)) yield return null;
                    Input(Key.A);
                    yield return null;
                    Input();
                    Assert.AreEqual(5, m.Index, "Early A must commit now");
                    Assert.IsTrue(st.Flashing);
                    Assert.AreEqual("MISS   -10", st.ResultLabel);
                }
                else while (Waiting(st.Audio.Time < m.Next - .3 && m.Index == i)) yield return null;
                while (Waiting(m.Index == i)) { Sample(log,st); yield return null; }
                Sample(log,st);
                Assert.AreEqual(i+1,m.Index);
                Assert.AreEqual(40-10*i,m.Player);
                Assert.IsFalse(m.Hit);
            }
            Assert.AreEqual(Result.Defeat,m.Outcome);
            Assert.That(m.LastChange,Is.InRange(35.625,35.85));
            Shot(tag + "-terminal");
            double start=Time.unscaledTimeAsDouble;
            double edgeAt=start+39.375-m.LastChange;
            bool requested=false;
            void AtEdge()
            {
                if (requested || Time.unscaledTimeAsDouble < edgeAt) return;
                requested=true;
                Input(Key.Escape,Key.A,Key.Enter);
            }
            if (tag=="edge") InputSystem.onBeforeUpdate += AtEdge;
            try
            {
                int frame=0;
                while (Waiting(st != null && Time.unscaledTimeAsDouble < edgeAt + .4))
                {
                    Sample(log,st);
                    double now=Time.unscaledTimeAsDouble;
                    if (requested) break;
                    if (tag=="early" || (tag=="near" && now>=edgeAt-.105))
                    {
                        requested=true;
                        Input(Key.Escape,Key.A,Key.Enter);
                    }
                    else if (st.MeterX < 0)
                    {
                        Shot(tag + "-defeat");
                        if (tag=="retry") Input(Key.Enter);
                        else if (tag=="result") Input(Key.Escape);
                        else Assert.Fail("Missed Escape injection");
                        requested=true;
                    }
                    else if (frame==0)
                    {
                        Input(Key.A,Key.Enter);
                        Vector2 point=st.Offset+st.Row(0).center*st.Scale;
                        point.y=Screen.height-point.y;
                        mouse.MakeCurrent();
                        InputSystem.QueueStateEvent(mouse,new MouseState {position=point}.WithButton(MouseButton.Left));
                    }
                    else if (frame==2)
                    {
                        Input();
                        InputSystem.QueueStateEvent(mouse,new MouseState());
                    }
                    if (st.MeterX>=1140) Shot(tag+"-right");
                    frame++;
                    yield return null;
                }
                if (tag!="edge") yield return null;
                if (st!=null)
                {
                    Sample(log,st);
                    Debug.Log(System.FormattableString.Invariant(
                        $"C1P {tag} inputX={st.MeterX:F3} defeat={m.LastChange:F6} elapsed={Time.unscaledTimeAsDouble-start:F6}"));
                    Shot(tag+"-action");
                }
            }
            finally
            {
                InputSystem.onBeforeUpdate -= AtEdge;
            }
            Assert.AreEqual(0,m.Player);
            Assert.AreEqual(5,m.Index);
            Assert.IsTrue(requested);
            if (tag=="edge") Assert.AreEqual(1140f,st.MeterX);
            Input();
            yield return null;
            if (tag=="early") { Input(Key.Escape); yield return null; Input(); }
            yield return new WaitForSecondsRealtime(.55f);
            if (tag!="retry")
            {
                Assert.AreEqual(1,menus,"Escape must load menu exactly once");
                Assert.AreEqual(0,fights);
                Assert.IsNull(Current.Match);
                Assert.AreEqual(1,Object.FindObjectsByType<Channel>().Length);
                Shot(tag+"-menu");
                yield return null;
                Input(Key.Enter);
                yield return null;
                Input();
                yield return new WaitForSecondsRealtime(.75f);
            }
            else Assert.AreEqual(0,menus);
            var fresh=Current;
            Assert.AreEqual(1,fights);
            Assert.AreEqual(50,fresh.Match.Player);
            Assert.AreEqual(0,fresh.Match.Index);
            Assert.AreEqual(140f,fresh.MeterX);
            Assert.IsFalse(Active(fresh));
            Assert.That(fresh.Audio.Time,Is.InRange(-.26,1.5));
            Assert.AreEqual(2,Object.FindObjectsByType<Channel>().Length);
            Assert.IsTrue(fresh.Audio.player.Source.isPlaying && fresh.Audio.rival.Source.isPlaying);
            for(int i=0;i<4;i++) Assert.AreEqual(prefs[i],fresh.Audio.options[i]);
            Shot(tag+"-fresh");
            yield return null;
        }
    }
}
