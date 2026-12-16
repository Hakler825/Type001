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
        const string BuildLabel = "Development Build 0.0.2  /  SLICE 1 CANDIDATE";
        const float PixelsPerBeat = 125f;
        const float HalfTrack = (float)Rules.TravelBeats * PixelsPerBeat;
        static readonly Color card = new Color32(18, 26, 43, 255);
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
            Text(BuildLabel,764,34,17,grey,470);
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
            return Position(st, st.MeterTime);
        }

        static float Position(Stage st, double meterTime)
        {
            float until = (float)(st.MeterTarget - meterTime);
            return 640 - Mathf.Clamp(until * (float)st.rules.bpm / 60 * PixelsPerBeat, -HalfTrack, HalfTrack);
        }

        static void Score(float x, string name, int value, Color accent)
        {
            Box(x, 87, 348, 142, card);
            Box(x, 87, 348, 3, accent);
            Text(name, x, 99, 18, accent, 348);
            Text(value + "%", x, 125, 68, white, 348);
        }

        static void Fight(Stage st)
        {
            var m = st.Match;
            var r = m.rules;
            double time = st.Audio.Time;
            int sec = Mathf.CeilToInt(Mathf.Clamp((float)(r.duration - time), 0, (float)r.duration));
            Score(140, "PLAYER    /    PRISM", m.Player, mint);
            Score(792, "OPPONENT    /    ALLOY", m.Rival, pink);
            Text($"{sec/60:00}:{sec%60:00}", 488, 117, 48, white, 304);

            Box(140, 247, 1000, 24, pink);
            Box(140, 247, 1000f * m.Player / r.maximum, 24, mint);
            Box(638, 239, 4, 40, white);
            if (!st.Traversing && m.Outcome != Result.Playing)
            {
                Text(m.Outcome.ToString(), 0, 298, 66, m.Outcome == Result.Defeat ? pink : mint, 1280);
                Buttons(st, end);
                return;
            }

            // Keep the unresolved marker and cue on the same DSP sample.
            string cue = st.CueAt(time);
            if (cue.Length != 0) Text(cue, 0, 325, 32, m.Open(time) ? white : grey, 1280);
            float width = (float)(PixelsPerBeat * r.window * r.bpm / 60);
            float left = 640 - width / 2;
            Box(132, 397, 1016, 88, card);
            Box(140, 405, 1000, 72, st.Flashing ? (m.Hit ? hitStrip : missStrip) : slate);
            for (int i = 1; i < 8; i++)
                if (i != 4) Box(140 + PixelsPerBeat * i, 430, 2, 22, grey);
            Box(left, 405, width, 72, zone);
            Box(left, 397, width, 3, grey);
            Box(left, 482, width, 3, grey);
            float pos = Position(st, st.Traversing ? st.MeterTime : time);
            Box(pos - 4, 395, 8, 92, white);

            string label = st.ResultLabel;
            if (label.Length != 0) Text(label, 0, 505, 38, m.Hit ? mint : pink, 1280);
            else if (st.IdleHint.Length != 0) Text(st.IdleHint, 0, 520, 23, grey, 1280);
        }
    }
}
