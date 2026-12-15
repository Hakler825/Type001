using System;
using System.IO;

public static class Render002 {
 const int R=48000;
 const double Tau=2*Math.PI;
 static void Write(string path,float[] x,double gain){
 using(var w=new BinaryWriter(File.Create(path))){
 w.Write(0x46464952);w.Write(36+x.Length*2);w.Write(0x45564157);w.Write(0x20746d66);
 w.Write(16);w.Write((short)1);w.Write((short)2);w.Write(R);w.Write(R*4);w.Write((short)4);w.Write((short)16);
 w.Write(0x61746164);w.Write(x.Length*2);
 foreach(float v in x) w.Write((short)Math.Round(v*gain*32767));
 }}
 public static void Main(string[] args){
 if(args.Length!=1||!Directory.Exists(args[0])) throw new ArgumentException("Supply the Resources folder.");
 string[] names={"Prism.wav","Alloy.wav","Probe.wav"};
 string[] hashes={"BAB4085211B3E5C4F127EFC805AB3BBF361C9DB121041B6885E6282EF1128ABD","22CC2978E064FCAE1389DB90F44A6E32736123310A46B8BB14EE3681BC9123E6","E8637A7E304F21D57369376643C48191ACDD2D9772FE303162F44A2B56F1A99D"};
 string tmp=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
 Run(tmp);
 for(int i=0;i<names.Length;i++){
 string src=Path.Combine(tmp,names[i]),dest=Path.Combine(args[0],names[i]);
 if(Hash(src)!=hashes[i])throw new IOException("Unexpected render: "+src);
 if(File.Exists(dest)){
 if(Hash(dest)!=hashes[i])throw new IOException("Preserving existing work: "+dest);
 File.Delete(src);
 }else File.Move(src,dest);
 }
 Directory.Delete(tmp);
 Console.WriteLine("Verified all WAV files.");
 }
 static string Hash(string path){
 using(var h=System.Security.Cryptography.SHA256.Create())
 using(var file=File.OpenRead(path))return BitConverter.ToString(h.ComputeHash(file)).Replace("-","");
 }
 public static void Run(string dir){
 var tone=new float[9*R];for(int i=0;i<tone.Length/2;i++){
 double t=i/(double)R, u=t%1.5;
 float v=(float)(.5*Math.Sin(Tau*440*t)*Math.Max(0,Math.Min(1,Math.Min(u,1.4-u)*20)));
 tone[2*i]=t>=1.5&&t<3?0:v;tone[2*i+1]=t<1.5?0:v;
 }Write(dir+"/Probe.wav",tone,1);
 for(int side=0;side<2;side++){
 var x=new float[180*R];var rand=new Random(220+side);
 int[] root={0,-2,-5,-2,0,3,-2,-5};
 int[] seq=side==0?new int[]{12,19,24,27,19,15,24,19,12,19,27,31,24,19,15,19}:new int[]{0,7,12,0,15,7,0,10,12,3,7,15,12,7,10,3};
 double last=0,sum=0,peak=0;
 for(int i=0;i<x.Length/2;i++){
 double t=i/(double)R,b=i/22500.0,u=b%1*.46875,h=b%.5*.46875,s=b%.25*.46875;
 int k=(int)b,step=(int)(b*4);
 double ramp=Math.Max(0,(b%16-12)/4),lift=ramp*ramp;
 double f=55*Math.Pow(2,root[(k/16)%8]/12.0),note=f*Math.Pow(2,seq[(step/2+4*(k/32))%16]/12.0);
 double noise=rand.NextDouble()*2-1,hi=noise-last;last=noise;
 double kick=Math.Sin(Tau*(49*u+2.8*(1-Math.Exp(-45*u))))*Math.Exp(-10*u)*(ramp>.75?0:1);
 double bass=Math.Sin(Tau*f*h+.55*Math.Sin(Tau*2*f*h))*Math.Exp(-8*h)*Math.Min(1,h*200)*Math.Min(1,(.234375-h)*100);
 double lead=Math.Sin(Tau*note*h+(side==0?1.5:3)*Math.Exp(-18*h)*Math.Sin(Tau*note*(side==0?2:3)*h))*Math.Exp(-(side==0?10:15)*h)*Math.Min(1,h*350)*Math.Min(1,(.234375-h)*160);
 double drum=hi*(.09+.12*(b%1>.5?1:0))*Math.Exp(-75*s)+(k%2==1?.22*noise*Math.Exp(-22*u):0);
 double build=lift*(.32*noise+.25*Math.Sin(Tau*(240*(b%16)+13*(b%16)*(b%16))))+lift*.3*noise*Math.Exp(-50*(s%.05859375));
 double mix=.83*kick+(.48*bass*(side==0?.82:1.12)+lead*(side==0?.44:.52))*Math.Min(1,u*14)*(1-lift)+drum+build;
 for(int c=0;c<2;c++){
 double v=Math.Tanh(mix+.095*lead*Math.Sin(2*t)*(c==0?1:-1))*Math.Min(1,(90-t)*5);
 x[2*i+c]=(float)v;sum+=v*v;peak=Math.Max(peak,Math.Abs(v));
 }}
 double rms=Math.Sqrt(sum/x.Length),gain=Math.Min(.66/peak,.163/rms);
 Console.WriteLine("Track "+side+" dBFS peak "+20*Math.Log10(gain*peak)+" RMS "+20*Math.Log10(rms*gain));
 Write(dir+(side==0?"/Prism.wav":"/Alloy.wav"),x,gain);
 }}}
