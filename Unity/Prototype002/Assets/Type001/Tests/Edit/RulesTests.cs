using NUnit.Framework;
using UnityEngine;
namespace Type001.Tests
{
    public class RulesTests
    {
        [Test] public void Edges(){
            var b=new Battle(new Rules());double t=b.Next;
            Assert.IsFalse(b.Open(t-.151));Assert.IsTrue(b.Open(t-.149));
            Assert.IsTrue(b.Open(t+.149));Assert.IsFalse(b.Open(t+.151));
            b.Update(t,true);Assert.AreEqual(55,b.Player);
            b.Update(t+.02,false);b.Update(t+.03,true);Assert.AreEqual(55,b.Player);
            b.Update(b.Next,true);b.Update(b.Next+.16,true);Assert.AreEqual(45,b.Player);
            Assert.AreEqual(55,b.Rival);
        }
        [Test] public void EarlyHoldAndMiss(){
            var b=new Battle(new Rules());b.Update(1,true);b.Update(7.5,true);b.Update(7.66,true);
            Assert.AreEqual(40,b.Player);
            b.Update(38,false);Assert.AreEqual(0,b.Player);Assert.AreEqual(Result.Defeat,b.Outcome);
        }
        [TestCase(30,12,Result.Victory,100)]
        [TestCase(60,8,Result.Draw,50)]
        [TestCase(144,7,Result.Defeat,35)]
        public void Timeline(int fps,int hits,Result expected,int final){
            var r=new Rules();var b=new Battle(r);
            for(int frame=0;frame<=90*fps;frame++){
                double t=frame/(double)fps;
                b.Update(t,b.Index<hits&&b.Open(t));
                Assert.AreEqual(100,b.Player+b.Rival);
            }
            Assert.AreEqual(expected,b.Outcome);Assert.AreEqual(final,b.Player);
        }
        [Test] public void Settings(){
            string key=System.Guid.NewGuid().ToString();
            var o=new Options(key);
            try {
                for(int i=0;i<4;i++){
                    Assert.AreEqual(i==0?70:0,o[i]);o[i]=-999;Assert.AreEqual(Options.Min[i],o[i]);
                    o[i]=999;Assert.AreEqual(Options.Max[i],o[i]);
                }
                o.Save();var other=new Options(key);
                for(int i=0;i<4;i++)Assert.AreEqual(Options.Max[i],other[i]);
                other.Defaults();Assert.AreEqual(70,other[0]);Assert.AreEqual(0,other[1]);
            }finally{for(int i=0;i<4;i++)PlayerPrefs.DeleteKey(key+i);PlayerPrefs.Save();}
        }
    }
}