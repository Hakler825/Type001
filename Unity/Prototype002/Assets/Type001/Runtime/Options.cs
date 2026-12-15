using UnityEngine;
namespace Type001
{
    public sealed class Options
    {
        public static readonly string[] Names = {"Master volume","Bass","Treble","Speaker balance"};
        public static readonly int[] Min = {0,-8,-8,-100}, Max = {100,8,8,100};
        readonly int[] values = {70,0,0,0};
        readonly string prefix;
        public Options(string key="Type001.002.") { prefix=key; Load(); }
        public int this[int i] {
            get => values[i];
            set => values[i]=Mathf.Clamp(value,Min[i],Max[i]);
        }
        public void Load() { for(int i=0;i<4;i++) this[i]=PlayerPrefs.GetInt(prefix+i,i==0?70:0); }
        public void Defaults() { for(int i=0;i<4;i++) this[i]=i==0?70:0; }
        public void Save() { for(int i=0;i<4;i++) PlayerPrefs.SetInt(prefix+i,this[i]); PlayerPrefs.Save(); }
        public string Value(int i) => i==0 ? this[i]+"%" : i==3 ?
            (this[i]==0?"Center":Mathf.Abs(this[i])+"% "+(this[i]<0?"L":"R")) : this[i]+" dB";
    }
}