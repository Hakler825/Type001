using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using System.Collections;
namespace Type001.Tests
{
    public class SceneTests
    {
        [UnityTest] public IEnumerator ScheduledPairAndReset(){
            yield return SceneManager.LoadSceneAsync("TestingBattle");
            yield return new WaitForSecondsRealtime(.85f);
            var s=Object.FindFirstObjectByType<Stage>();
            Assert.AreEqual(50,s.Match.Player);
            var a=s.Audio.player.Source;var b=s.Audio.rival.Source;
            Assert.AreEqual(90,a.clip.length,.01);Assert.AreEqual(90,b.clip.length,.01);
            Debug.Log($"DSP {s.Audio.Time} samples {a.timeSamples}/{b.timeSamples}");
            Assert.Greater(a.timeSamples,0);Assert.LessOrEqual(Mathf.Abs(a.timeSamples-b.timeSamples),1024);
            s.Match.Update(39,false);Assert.AreEqual(Result.Defeat,s.Match.Outcome);
            s.Confirm();yield return new WaitForSecondsRealtime(.85f);
            var stages=Object.FindObjectsByType<Stage>();
            Assert.AreEqual(1,stages.Length);Assert.AreEqual(50,stages[0].Match.Player);
            Assert.AreEqual(0,stages[0].Match.Index);Assert.Less(stages[0].Audio.Time,2);
            yield return SceneManager.LoadSceneAsync("MainMenu");yield return null;
            Assert.AreEqual(1,Object.FindObjectsByType<Channel>().Length);
        }
    }
}