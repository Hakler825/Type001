using System;

namespace Type001
{
    [Serializable]
    public class Rules
    {
        public int start = 50, reward = 5, penalty = 10, minimum = 0, maximum = 100;
        public double duration = 90, window = .3, bpm = 128;
        public int[] beats = {16,32,48,64,80,96,112,128,144,160,176,184};
        public const double TravelBeats = 4.0;
        public const double CommitmentLeadBeats = 4.0;
        public double Travel => TravelBeats * 60 / bpm;
        public double Lead => CommitmentLeadBeats * 60 / bpm;
        public double At(int i) => beats[i] * 60 / bpm;
    }

    public enum Result { Playing, Victory, Defeat, Draw }

    public sealed class Battle
    {
        public readonly Rules rules;
        public int Player { get; private set; }
        public int Rival => rules.maximum - Player;
        public int Index { get; private set; }
        public double Next => Index < rules.beats.Length ? rules.At(Index) : double.PositiveInfinity;
        public Result Outcome { get; private set; }
        public double LastChange { get; private set; } = -10;
        public bool Hit { get; private set; }
        bool held;

        public Battle(Rules config) { rules = config; Player = config.start; }
        public bool Open(double t) => Outcome == Result.Playing && Math.Abs(t - Next) <= rules.window / 2;
        void Resolve(bool hit, double t)
        {
            Index++;
            LastChange = t;
            Hit = hit;
            Player = Math.Clamp(Player + (hit ? rules.reward : -rules.penalty), rules.minimum, rules.maximum);
            if (Player == rules.minimum) Outcome = Result.Defeat;
        }
        public void Update(double time, bool down)
        {
            bool fresh = down && !held;
            held = down;
            if (Outcome != Result.Playing) return;
            while (time > Next + rules.window / 2 && Outcome == Result.Playing) Resolve(false, time);
            if (Outcome == Result.Playing && fresh && time >= 0 && time >= Next - rules.Lead)
            {
                // Only an approach press can miss early. A rounded upper cutoff
                // outside Open still uses the strict expiry test above.
                if (Open(time)) Resolve(true, time);
                else if (time < Next) Resolve(false, time);
            }
            if (time >= rules.duration && Outcome == Result.Playing)
                Outcome = Player == Rival ? Result.Draw : Player > Rival ? Result.Victory : Result.Defeat;
        }
    }
}