using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Collections;
using System.IO;
namespace Type001.Tests
{
    public class PlaybackTests
    {
        Keyboard keyboard;
        bool background;
        Stage ScreenStage => Object.FindFirstObjectByType<Stage>();
        [SetUp] public void Start(){
            background=Application.runInBackground;
            Application.runInBackground=true;
            keyboard=InputSystem.AddDevice<Keyboard>();
            Directory.CreateDirectory("TestResults");
        }
        [TearDown] public void Finish(){
            InputSystem.RemoveDevice(keyboard);
            Application.runInBackground=background;
        }
        IEnumerator Tap(Key key){
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
            yield return null;yield return null;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            yield return null;yield return null;
        }
        IEnumerator Shot(string name){
            yield return null;
            ScreenCapture.CaptureScreenshot(Path.GetFullPath("TestResults/"+name+".png"));
            yield return null;yield return null;
        }
        [UnityTest,Timeout(155000)]
        public IEnumerator FullTimeline(){
            yield return SceneManager.LoadSceneAsync("TestingBattle");yield return null;
            var st=ScreenStage;var deck=st.Audio;var m=st.Match;
            int checkpoint=1;float maxPeak=0;int skew=0;
            while(m.Outcome==Result.Playing){
                var p=deck.player;var q=deck.rival;
                double t=deck.Time;
                if(t>1 && t<89){
                    maxPeak=Mathf.Max(maxPeak,Mathf.Max(p.peakL,p.peakR)+Mathf.Max(q.peakL,q.peakR));
                    skew=Mathf.Max(skew,Mathf.Abs(p.Source.timeSamples-q.Source.timeSamples));
                }
                if(t>=checkpoint){
                    Debug.Log($"Clock {t:F4} A={p.Source.timeSamples} B={q.Source.timeSamples} Hz={p.Source.clip.frequency} delta={t-p.Source.time:F4} dominance={m.Player} peaks={p.peakL:F5}/{q.peakL:F5}");
                    checkpoint+=10;
                }
                if(t>=m.Next-.065)yield return Tap(Key.A);
                else yield return null;
            }
            Debug.Log($"Full battle {m.Outcome} player={m.Player} maxSampleSkew={skew} conservativePeak={maxPeak}");
            Assert.AreEqual(Result.Victory,m.Outcome);
            Assert.AreEqual(100,m.Player);
            Assert.LessOrEqual(skew,1024);
            Assert.Greater(maxPeak,.01f);Assert.Less(maxPeak,1f);
        }
        [UnityTest,Timeout(90000)]
        public IEnumerator Walkthrough(){
            yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;
            yield return Shot("Menu");
            yield return Tap(Key.S);yield return Tap(Key.Enter);
            Assert.IsTrue(ScreenStage.OptionsOpen);
            yield return Shot("Options");
            for(int i=0;i<4;i++)yield return Tap(Key.S);
            yield return Tap(Key.Enter);
            var deck=ScreenStage.Audio;
            for(int i=0;i<3;i++){
                yield return new WaitForSecondsRealtime(i==0?.75f:1.45f);
                Debug.Log($"Probe {deck.Speaker} L={deck.player.peakL} R={deck.player.peakR}");
                Assert.AreEqual(i,deck.Speaker);
                yield return Shot(new[]{"Left","Right","Stereo"}[i]);
            }
            yield return Tap(Key.Escape);yield return Tap(Key.W);yield return Tap(Key.Enter);
            yield return new WaitForSecondsRealtime(1);
            var st=ScreenStage;
            var m=st.Match;deck=st.Audio;
            Assert.IsNotNull(m);yield return Shot("Equal");
            Debug.Log($"Sync {deck.Time} samples {deck.player.Source.timeSamples}/{deck.rival.Source.timeSamples}");
            while(deck.Time<m.Next-.13)yield return null;
            yield return Shot("Window");
            yield return Tap(Key.A);yield return Shot("Hit");
            Assert.AreEqual(55,m.Player);
            while(deck.Time<15.3)yield return null;
            yield return Shot("Miss");Assert.AreEqual(45,m.Player);
            Debug.Log($"Sync {deck.Time} samples {deck.player.Source.timeSamples}/{deck.rival.Source.timeSamples}");
            // Fast forward the deterministic model only for terminal UI evidence.
            for(int i=m.Index;i<m.rules.beats.Length;i++){
                double moment=m.Next;m.Update(moment-.2,false);m.Update(moment,true);
            }
            m.Update(90,false);deck.Fade();yield return Shot("Victory");
            Assert.AreEqual(Result.Victory,m.Outcome);
            yield return Tap(Key.Enter);yield return new WaitForSecondsRealtime(1);
            m=ScreenStage.Match;Assert.AreEqual(50,m.Player);
            m.Update(40,false);ScreenStage.Audio.Fade();yield return Shot("Defeat");
            Assert.AreEqual(Result.Defeat,m.Outcome);
            yield return Tap(Key.S);yield return Tap(Key.Enter);yield return new WaitForSecondsRealtime(1);
            Assert.IsNull(ScreenStage.Match);
        }
    }
}