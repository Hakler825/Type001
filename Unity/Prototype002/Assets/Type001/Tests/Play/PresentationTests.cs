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
    public class PresentationTests
    {
        Keyboard keys;
        int originalRate, originalSync;
        bool background;
        InputSettings.BackgroundBehavior inputPolicy;
#if UNITY_EDITOR
        InputSettings.EditorInputBehaviorInPlayMode routing;
#endif
        const string Folder = "TestResults/C1P/";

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
        void Sample(StringBuilder log, Stage st)
        {
            var m = st.Match;
            log.AppendLine(System.FormattableString.Invariant(
                $"{Time.frameCount},{Time.unscaledTimeAsDouble:F7},{st.Audio.Time:F7},{m.Index},{m.Hit},{m.Player},{m.Outcome},{m.LastChange:F7},{st.MeterX:F3},{Active(st)}"));
        }
        static StringBuilder Trace() => new StringBuilder("frame,clock,dsp,index,hit,player,outcome,resolved,x,flash\n");

        [UnityTest, Timeout(145000)] public IEnumerator FinalHit30() => Timeline(30, true, false);
        [UnityTest, Timeout(145000)] public IEnumerator FinalMiss60() => Timeline(60, false, false);
        [UnityTest] public IEnumerator HighRate144() => Timeline(144, true, false);
        [UnityTest] public IEnumerator DurationOverride() => Timeline(60, true, true);

        IEnumerator Timeline(int rate, bool lastHit, bool custom)
        {
            string tag = custom ? "override" : "fps" + rate;
            Application.targetFrameRate = rate;
            yield return SceneManager.LoadSceneAsync("TestingBattle");
            yield return null;
            var st = Current;
            var m = st.Match;
            if (custom && Duration != null) Duration.SetValue(st, .25);
            double duration = custom ? .25 : .15;
            var log = Trace();
            var issues = new System.Collections.Generic.List<string>();
            int count = rate == 144 || custom ? 1 : 12;
            int expected = 50;
            for (int i = 0; i < count; i++)
            {
                double target = m.rules.At(i);
                bool hit = i != 1 && (i != 11 || lastHit);
                while (st.Audio.Time < target - .55) yield return null;
                int frame = Time.frameCount, pulses = 0, late = 0;
                double start = Time.unscaledTimeAsDouble, on = -1, off = -1, interval = 0;
                double prev = start, edge = -1;
                float priorX = -1;
                bool pressed = false, resolved = false, lit = false, reset = false;
                bool past = false, earlyReset = false, boundary = false;
                expected = Mathf.Clamp(expected + (hit ? 5 : -10), 0, 100);
                while (st.Audio.Time < target + 2.18)
                {
                    double now = Time.unscaledTimeAsDouble, t = st.Audio.Time;
                    float x = st.MeterX;
                    bool active = Active(st);
                    Sample(log, st);
                    if (hit && !pressed && t >= target - .065)
                    {
                        Input(Key.A);
                        pressed = true;
                    }
                    if (m.Index == i + 1)
                    {
                        Assert.AreEqual(hit, m.Hit, "Classification at " + (i+1));
                        Assert.AreEqual(expected, m.Player, "Dominance at " + (i+1));
                        if (!resolved)
                        {
                            resolved = true;
                            if (!active) issues.Add("no flash on resolution " + (i+1));
                            if (i < 2 || i == 11) Shot(tag + "-resolve-" + (i+1));
                        }
                        if (late == 0 || late == 6) Input(Key.A);
                        if (late == 4 || late == 8) Input();
                        late++;
                        if (x > 750 && x < 1140) past = true;
                        if (x >= 1140 && edge < 0) edge = t - target;
                        if (x < priorX - 1 && !reset)
                        {
                            reset = true;
                            earlyReset = t < target + 1.875 - .025;
                        }
                        if (i == 10 && !boundary && t >= target + 1.875)
                        {
                            boundary = true;
                            if (x > 240 || priorX < 1040) issues.Add("boundary precedence");
                            Shot(tag + "-boundary");
                        }
                        if (i == 10 && t >= target + 1.77 && t < target + 1.875)
                            Shot(tag + "-before-" + Time.frameCount);
                        if (i == 11 && edge >= 0 && !reset && priorX < 1140) Shot(tag + "-lastedge");
                    }
                    if (active && !lit) { on = now; pulses++; }
                    if (!active && lit) { off = now; interval = now - prev; }
                    lit = active;
                    prev = now;
                    priorX = x;
                    yield return null;
                }
                Assert.IsTrue(resolved);
                Assert.AreEqual(i + 1, m.Index);
                double elapsed = off - on;
                double fps = (Time.frameCount - frame) / (Time.unscaledTimeAsDouble - start);
                Debug.Log(System.FormattableString.Invariant(
                    $"C1P {tag} drop={i+1} fps={fps:F2} sync={QualitySettings.vSyncCount} flashes={pulses} seconds={elapsed:F7} lastFrame={interval:F7} edge={edge:F5} reset={reset}"));
                if (!past || !reset || earlyReset || (i != 10 && (edge < 1.84 || edge > 2.12)) ||
                    (i == 10 && !boundary)) issues.Add("traversal " + (i+1));
                if (pulses != 1 || elapsed + .000001 < duration || elapsed > duration + interval + .000001)
                    issues.Add("duration " + (i+1));
            }
            if (count == 12)
            {
                Assert.AreEqual(Result.Playing, m.Outcome);
                while (m.Outcome == Result.Playing) yield return null;
                Assert.AreEqual(Result.Victory, m.Outcome);
            }
            File.WriteAllText(Folder + tag + ".csv", log.ToString());
            Assert.IsEmpty(issues, string.Join(", ", issues));
        }

        [UnityTest, Timeout(80000)] public IEnumerator EscapeEarly() => Terminal("early");
        [UnityTest, Timeout(80000)] public IEnumerator EscapeNear() => Terminal("near");
        [UnityTest, Timeout(80000)] public IEnumerator EscapeEdge() => Terminal("edge");
        [UnityTest, Timeout(80000)] public IEnumerator EscapeResult() => Terminal("result");
        [UnityTest, Timeout(80000)] public IEnumerator NoEscapeRetry() => Terminal("retry");

        IEnumerator Terminal(string tag)
        {
            Application.targetFrameRate = 60;
            yield return SceneManager.LoadSceneAsync("TestingBattle");
            yield return null;
            var st = Current;
            var m = st.Match;
            var log = Trace();
            int[] prefs = new int[4];
            for (int i=0;i<4;i++) prefs[i]=st.Audio.options[i];
            menus = fights = 0;
            SceneManager.sceneLoaded += Loaded;
            for (int i=0;i<5;i++)
            {
                while (st.Audio.Time < m.Next - .3 && m.Index == i) yield return null;
                while (m.Index == i) { Sample(log,st); yield return null; }
                Sample(log,st);
                Assert.AreEqual(i+1,m.Index);
                Assert.AreEqual(40-10*i,m.Player);
                Assert.IsFalse(m.Hit);
            }
            Assert.AreEqual(Result.Defeat,m.Outcome);
            Assert.That(m.LastChange,Is.InRange(37.65,37.85));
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
                while (st != null && Time.unscaledTimeAsDouble < edgeAt + .4)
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
                File.WriteAllText(Folder + tag + ".csv",log.ToString());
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
