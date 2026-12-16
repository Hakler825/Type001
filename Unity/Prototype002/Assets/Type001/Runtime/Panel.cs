using UnityEngine;
namespace Type001
{
    static class Panel
    {
        static readonly Color mint=new Color32(89,248,194,255), ink=new Color32(9,14,25,255),
            grey=new Color32(171,186,212,255), pink=new Color32(255,120,148,255),
            slate=new Color32(32,43,64,255), blue=new Color32(42,129,255,255), white=Color.white;
        static readonly Color zone = new Color32(92,97,235,255),
            hitStrip = new Color32(22,128,60,255), missStrip = new Color32(198,40,40,255);
        static readonly string[] menu={"Testing Battle","Options","Exit Game"};
        static readonly string[] options={"Master volume","Bass","Treble","Speaker balance","Test Audio","Restore Defaults","Back"};
        static readonly string[] end={"Retry","Return to Main Menu"};
        static readonly string[] channels={"LEFT","RIGHT","STEREO"};
        static GUIStyle style;
        static void Box(float x,float y,float w,float h,Color c){
            GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=white;
        }
        static void Text(string s,float x,float y,int size,Color c,float width=0){
            style.fontSize=size;style.normal.textColor=c;
            style.alignment=width>0?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
            GUI.Label(new Rect(x,y,width>0?width:1280-x,size*1.45f),s,style);
        }
        static void Buttons(Stage st,string[] rows){
            for(int i=0;i<rows.Length;i++){
                Rect r=st.Row(i);bool focus=i==st.Selection;Color fg=focus?ink:white;
                Box(r.x,r.y,r.width,r.height,focus?mint:slate);
                Text(rows[i],r.x+25,r.center.y-18,25,fg);
                if(rows==options&&i<4){
                    var settings=st.Audio.options;
                    float v=Mathf.InverseLerp(Options.Min[i],Options.Max[i],settings[i]);
                    Box(550,r.center.y-2,345,4,focus?grey:ink);
                    Box(550,r.center.y-2,345*v,4,focus?ink:mint);
                    Box(545+345*v,r.center.y-11,10,22,fg);
                    Text(settings.Value(i),905,r.center.y-16,21,fg,140);
                }else Text(">",r.xMax-48,r.center.y-18,25,fg);
            }
        }
        public static void Paint(Stage st){
            style??=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,wordWrap=false,padding=new RectOffset()};
            GUI.matrix=Matrix4x4.TRS(st.Offset,Quaternion.identity,Vector3.one*st.Scale);
            Box(0,0,1280,720,ink);
            Text("SINMAGE   /   STUDIOS",60,34,17,mint);
            Text("Development Build 0.0.2",987,34,17,grey);
            if(st.Match!=null)Fight(st);
            else if(st.OptionsOpen){
                Text("Audio options",0,57,40,white,1280); Buttons(st,options);
                int active=st.Audio.Speaker;
                if(active>=0)for(int i=0;i<3;i++){
                    Box(330+i*210,608,195,44,i==active?blue:slate);
                    Text(channels[i],330+i*210,615,20,white,195);
                }
                else Text("Start with low speaker volume. Test plays left, right, then stereo.",0,608,19,grey,1280);
            }else{
                Text("TYPE001",144,115,106,white);Text("MUSICAL BATTLE    /    128 BPM",153,254,20,mint);
                for(int i=0;i<38;i++){
                    float h=32+Mathf.Abs(Mathf.Sin(i*.28f)*Mathf.Cos(i*.12f))*380;
                    Box(760+10*i,350-h/2,6,h,Color.Lerp(mint,blue,i/38f));
                }
                Buttons(st,menu);
            }
            Text(st.Match!=null?"A   /   Buff                                         ESC   /   Main menu":
                "W S   /   Navigate           A D   /   Adjust           ENTER   /   Select           ESC   /   Back",0,666,17,grey,1280);
        }
        internal static float MeterX(Stage st)
        {
            var match = st.Match;
            if (!st.Traversing && match.Outcome != Result.Playing) return -1;
            float until = (float)(st.MeterTarget - st.MeterTime);
            return 640 - Mathf.Clamp(until * (float)match.rules.bpm / 60 * 125, -500, 500);
        }
        static void Fight(Stage st){
            var m=st.Match;var r=m.rules;double t=st.Audio.Time;
            int sec=Mathf.CeilToInt(Mathf.Clamp((float)(r.duration-t),0,(float)r.duration));
            Text($"{sec/60:00}:{sec%60:00}",0,75,48,white,1280);
            Text("PLAYER    /    PRISM",140,120,20,mint);Text("OPPONENT    /    ALLOY",902,120,20,pink);
            Text(m.Player+"%",140,153,58,white);Text(m.Rival+"%",905,153,58,white,225);
            Box(140,247,1000,24,pink);Box(140,247,1000*m.Player/r.maximum,24,mint);Box(638,239,4,40,white);
            if(!st.Traversing && m.Outcome!=Result.Playing){
                Text(m.Outcome.ToString(),0,298,66,m.Outcome==Result.Defeat?pink:mint,1280);Buttons(st,end);return;
            }
            float until=(float)(m.Next-t);bool open=m.Open(t);
            if(m.Outcome==Result.Playing) Text(open?"PRESS  A":float.IsInfinity(until)?"FINAL BARS":$"NEXT DROP    /    {until:0.0} s",0,326,33,open?white:grey,1280);
            Box(140,405,1000,72,st.Flashing ? (m.Hit ? hitStrip : missStrip) : slate);
            for(int i=0;i<=8;i++)Box(140+125*i,424,2,34,grey);
            float width=(float)(125*r.window*r.bpm/60);
            Box(640-width/2,405,width,72,zone);
            float pos=MeterX(st);
            Box(pos-4,395,8,92,white);
            if(st.MeterTime-m.LastChange<1.45)Text(m.Hit?"HIT   +"+r.reward:"MISS   -"+r.penalty,0,505,38,m.Hit?mint:pink,1280);
            else Text("Press A as the white line enters the blue zone",0,520,23,grey,1280);
        }
    }
}