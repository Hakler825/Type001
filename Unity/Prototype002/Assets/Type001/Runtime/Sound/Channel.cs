using UnityEngine;
using System;
namespace Type001
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class Channel : MonoBehaviour
    {
        public AudioSource Source {get;private set;}
        volatile float left,right,low,high;
        float l,r,b,t,blend,lp,hp;
        readonly float[] lows=new float[8], highs=new float[8];
        public volatile float peakL,peakR;
        public void Init(string clip)
        {
            Source=GetComponent<AudioSource>();
            Source.playOnAwake=false;
            Source.clip=Resources.Load<AudioClip>(clip);
            Source.clip.LoadAudioData();
            double step=2*Math.PI/AudioSettings.outputSampleRate;
            lp=(float)(1-Math.Exp(-220*step));
            hp=(float)(1-Math.Exp(-5200*step));
            blend=(float)(1-Math.Exp(-step/0.16));
        }
        public void Set(Options options,float weight)
        {
            float gain=options[0]*.01f*weight, pan=options[3]*.01f;
            left=gain*Mathf.Min(1,1-pan);
            right=gain*Mathf.Min(1,1+pan);
            low=Mathf.Pow(10, options[1]/20f)-1;
            high=Mathf.Pow(10, options[2]/20f)-1;
        }
        void OnAudioFilterRead(float[] data,int channels)
        {
            float a=0,d=0;
            for(int i=0;i<data.Length;i+=channels)
            {
                l+=(left-l)*blend; r+=(right-r)*blend;
                b+=(low-b)*blend; t+=(high-t)*blend;
                for(int c=0;c<channels;c++)
                {
                    float x=data[i+c];
                    lows[c]+=lp*(x-lows[c]);
                    highs[c]+=hp*(x-highs[c]);
                    float y=x+b*lows[c]+t*(x-highs[c]);
                    // Bound each stem before convex mixing, leaving master headroom.
                    float sample=.86f*(float)Math.Tanh(y)*(c==0?l:r);
                    data[i+c]=sample;
                    if(c==0)a=Math.Max(a,Math.Abs(sample));else d=Math.Max(d,Math.Abs(sample));
                }
            }
            peakL=a;peakR=d;
        }
    }
}
