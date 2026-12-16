using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
namespace Type001
{
    public sealed class Stage : MonoBehaviour
    {
        public Rules rules = new Rules();
        public Battle Match {get;private set;}
        public Deck Audio {get;private set;}
        // Read-only test observation in virtual pixels. Negative when hidden.
        public float MeterX => Match == null ? -1 : Panel.MeterX(this);
        // Visual duration only. Tests can vary this without changing the scoring window.
        internal double flashDuration = 0.15;
        public bool Flashing => Traversing && Time.unscaledTimeAsDouble - resolvedAt < flashDuration;
        int resolvedIndex = -1;
        double visualTime, resolvedAt;
        internal bool Traversing => resolvedIndex >= 0 && Match.Index == resolvedIndex + 1;
        internal double MeterTarget => Traversing ? rules.At(resolvedIndex) : Match.Next;
        internal double MeterTime => Traversing ? visualTime : Audio.Time;
        bool TerminalLock => Traversing && Match.Outcome != Result.Playing;

        public string Cue => !IsBattle || Match.Outcome != Result.Playing ? "" :
            Match.Open(Audio.Time) ? "PRESS  A" : double.IsInfinity(Match.Next) ? "FINAL BARS" :
            $"NEXT DROP    /    {(float)(Match.Next - Audio.Time):0.0} s";
        public string ResultLabel => !IsBattle || (!Traversing && Match.Outcome != Result.Playing) ||
            MeterTime - Match.LastChange >= 1.45 ? "" :
            Match.Hit ? "HIT   +" + rules.reward : "MISS   -" + rules.penalty;
        public string IdleHint => IsBattle && (Traversing || Match.Outcome == Result.Playing) &&
            ResultLabel.Length == 0 ? "Press A as the white line enters the blue zone" : "";

        void AdvanceMarker()
        {
            if (!Traversing) return;
            // Hold the clamped end for one frame before reset or defeat feedback.
            if (MeterX >= 1140) { resolvedIndex = -1; return; }
            // Fade clears Deck.Start. Only the terminal marker needs a local clock.
            visualTime = TerminalLock
                ? Match.LastChange + (Time.unscaledTimeAsDouble - resolvedAt)
                : Audio.Time;
            // Four beats from center to either edge. At the 11/12 seam the
            // next approach owns the frame that would hold the previous edge.
            double travel = 4 * 60.0 / rules.bpm;
            if (!TerminalLock && visualTime >= MeterTarget + travel &&
                visualTime >= Match.Next - travel)
                resolvedIndex = -1;
        }
        public bool OptionsOpen {get;private set;}
        public int Selection {get;private set;}
        public float Scale => Mathf.Min(Screen.width/1280f,Screen.height/720f);
        public Vector2 Offset => (new Vector2(Screen.width,Screen.height)-new Vector2(1280,720)*Scale)*.5f;
        string destination;
        int dragging=-1;
        bool IsBattle => Match!=null;
        int Items => IsBattle?2:OptionsOpen?7:3;
        public Rect Row(int i) => IsBattle ? new Rect(350,420+i*77,580,62) :
            OptionsOpen ? new Rect(230,133+i*66,820,55) : new Rect(150,312+i*85,530,68);
        void Start()
        {
            bool fight=gameObject.scene.name=="TestingBattle";
            Audio=new Deck(transform,fight);
            if(fight){ Match=new Battle(rules); Audio.Play(); }
        }
        void Navigate(string scene)
        {
            Audio.options.Save();
            Audio.Fade();
            destination=scene;
        }
        void Back()
        {
            if(IsBattle) Navigate("MainMenu");
            else if(OptionsOpen){
                Audio.options.Save(); Audio.Fade(); OptionsOpen=false; Selection=1; dragging=-1;
            }
        }
        public void Confirm()
        {
            if(destination!=null || TerminalLock)return;
            if(IsBattle){
                if(Match.Outcome!=Result.Playing)Navigate(Selection==0?"TestingBattle":"MainMenu");
            } else if(OptionsOpen){
                if(Selection==4)Audio.Play();
                if(Selection==5){Audio.options.Defaults(); Audio.options.Save();}
                if(Selection==6)Back();
            } else if(Selection==0)Navigate("TestingBattle");
            else if(Selection==1){OptionsOpen=true;Selection=0;}
            else {
                Audio.options.Save();
                Application.Quit();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#endif
            }
        }
        void Update()
        {
            if(Audio==null)return;
            Audio.Mix(IsBattle?Match.Player/(float)rules.maximum:1);
            if(destination!=null){
                if(Audio.Silent){enabled=false;SceneManager.LoadScene(destination);}
                return;
            }
            AdvanceMarker();
            var k=Keyboard.current;
            if(k!=null&&k.escapeKey.wasPressedThisFrame){Back();return;}
            if (TerminalLock) return;
            if(IsBattle&&Match.Outcome==Result.Playing){
                int previous = Match.Index;
                Match.Update(Audio.Time,k!=null&&(k.aKey.wasPressedThisFrame||k.aKey.isPressed));
                if (Match.Index != previous)
                {
                    resolvedIndex = Match.Index - 1;
                    visualTime = Match.LastChange;
                    resolvedAt = Time.unscaledTimeAsDouble;
                }
                if(Match.Outcome!=Result.Playing)Audio.Fade();
                return;
            }
            var m=Mouse.current;
            if(m!=null){
                var point=m.position.ReadValue(); point.y=Screen.height-point.y;
                point=(point-Offset)/Scale;
                bool click=m.leftButton.wasPressedThisFrame;
                if(!m.leftButton.isPressed&&dragging>=0){Audio.options.Save();dragging=-1;}
                if(click||m.delta.ReadValue().sqrMagnitude>0){
                    for(int i=0;i<Items;i++) if(Row(i).Contains(point)){
                        Selection=i;
                        if(click){
                            if(OptionsOpen&&i<4){if(point.x>=535)dragging=i;}
                            else{Confirm();return;}
                        }
                    }
                }
                if(dragging>=0){
                    int i=dragging;
                    Audio.options[i]=Mathf.RoundToInt(Mathf.Lerp(Options.Min[i],Options.Max[i],(point.x-550)/345));
                    return;
                }
            }
            if(k==null)return;
            if(k.wKey.wasPressedThisFrame||k.upArrowKey.wasPressedThisFrame)Selection=(Selection+Items-1)%Items;
            else if(k.sKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame)Selection=(Selection+1)%Items;
            else if(k.enterKey.wasPressedThisFrame||k.numpadEnterKey.wasPressedThisFrame)Confirm();
            else if(OptionsOpen&&Selection<4){
                int delta=k.dKey.wasPressedThisFrame||k.rightArrowKey.wasPressedThisFrame?1:
                    k.aKey.wasPressedThisFrame||k.leftArrowKey.wasPressedThisFrame?-1:0;
                if(delta!=0){Audio.options[Selection]+=delta;Audio.options.Save();}
            }
        }
        void OnGUI(){ if(Audio!=null && Event.current.type==EventType.Repaint)Panel.Paint(this); }
    }
}