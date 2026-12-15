using UnityEngine;
namespace Type001
{
    public sealed class Deck
    {
        public readonly Options options=new Options();
        public readonly Channel player, rival;
        public double Start {get;private set;} = -100;
        public double Time => AudioSettings.dspTime-Start;
        public int Speaker => rival==null && Time>=0 && Time<4.5 ? (int)(Time/1.5) : -1;
        bool fading;
        double stop;
        public Deck(Transform parent,bool battle)
        {
            Channel Make(string name) {
                var go=new GameObject(name);
                go.transform.SetParent(parent,false);
                var ch=go.AddComponent<Channel>();
                ch.Init(name);
                return ch;
            }
            player=Make(battle?"Prism":"Probe");
            if(battle)rival=Make("Alloy");
        }
        public void Play()
        {
            if(rival==null && Time<4.5)return;
            fading=false;
            Mix(.5f);
            Start=AudioSettings.dspTime+.25;
            player.Source.PlayScheduled(Start);
            if(rival!=null)rival.Source.PlayScheduled(Start);
        }
        public void Fade()
        {
            if(fading)return;
            fading=true;
            stop=AudioSettings.dspTime+.2;
            Mix(0);
        }
        public bool Silent => fading && AudioSettings.dspTime>=stop;
        public void Mix(float fraction)
        {
            player.Set(options,fading?0:rival==null?1:fraction);
            if(rival!=null)rival.Set(options,fading?0:1-fraction);
            if(Silent && Start!=-100) {
                player.Source.Stop();
                if(rival!=null)rival.Source.Stop();
                Start=-100;
            }
        }
    }
}
