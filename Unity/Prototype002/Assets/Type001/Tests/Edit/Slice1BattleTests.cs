using System;
using NUnit.Framework;

namespace Type001.Tests
{
    public class Slice1BattleTests
    {
        static Battle Fresh() => new Battle(new Rules());
        static double Step(double t, int delta) =>
            BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(t) + delta);

        public static double Edge(double target, int side, Func<double, bool> open)
        {
            long inside = BitConverter.DoubleToInt64Bits(target);
            long outside = BitConverter.DoubleToInt64Bits(target + side);
            int remaining = 64;
            while (Math.Abs(outside - inside) > 1)
            {
                if (remaining-- <= 0) Assert.Fail("Edge search exceeded 64 iterations");
                long mid = inside + (outside - inside) / 2;
                if (open(BitConverter.Int64BitsToDouble(mid))) inside = mid;
                else outside = mid;
            }
            double edge = BitConverter.Int64BitsToDouble(inside);
            Assert.IsTrue(open(edge));
            Assert.IsFalse(open(Step(edge, side)));
            UnityEngine.Debug.Log(FormattableString.Invariant(
                $"MODEL target={target:R} inclusive={edge:R} outside={Step(edge, side):R}"));
            return edge;
        }

        static void Check(Battle b, int index, int player, double time)
        {
            Assert.AreEqual(index, b.Index);
            Assert.AreEqual(player, b.Player);
            Assert.AreEqual(100 - player, b.Rival);
            Assert.AreEqual(time, b.LastChange);
        }

        [Test] public void A01_LeadInclusive()
        {
            var b = Fresh();
            b.Update(5.625, true);
            Check(b, 1, 40, 5.625);
            Assert.IsFalse(b.Hit);
        }

        [Test] public void A02_BeforeLeadHeld()
        {
            var b = Fresh();
            b.Update(Step(5.625, -1), true);
            b.Update(5.625, true);
            b.Update(7.5, true);
            Check(b, 0, 50, -10);
            b.Update(7.66, true);
            Check(b, 1, 40, 7.66);
        }

        [Test] public void A03_DoubleEdges()
        {
            foreach (int side in new[] { -1, 1 })
            {
                var b = Fresh();
                double edge = Edge(b.Next, side, b.Open);
                b.Update(edge, true);
                Check(b, 1, 55, edge);
                Assert.IsTrue(b.Hit);
                b = Fresh();
                double outside = Step(edge, side);
                b.Update(outside, true);
                Assert.IsFalse(b.Hit);
                // At rounded upper cutoff Open can be false while strict expiry is still pending.
                if (side < 0 || outside > 7.5 + .15) Check(b, 1, 40, outside);
                else
                {
                    Check(b, 0, 50, -10);
                    b.Update(Step(outside, 1), false);
                    Check(b, 1, 40, Step(outside, 1));
                }
            }
        }

        [Test] public void A04_NoRescue()
        {
            var b = Fresh();
            b.Update(6, true);
            b.Update(7, false);
            b.Update(7.5, true);
            b.Update(8, false);
            Check(b, 1, 40, 6);
        }

        [Test] public void A05_NoRepeat()
        {
            foreach (double t in new[] { 6.0, 7.5 })
            {
                var b = Fresh();
                b.Update(t, true);
                for (int i = 1; i <= 30; i++) b.Update(t + .01 * i, i % 2 == 0);
                Check(b, 1, t == 6 ? 40 : 55, t);
            }
        }

        static Battle AfterTen()
        {
            var b = Fresh();
            for (int i = 0; i < 10; i++)
            {
                double t = b.Next;
                b.Update(t, true);
                b.Update(t + .1, false);
            }
            return b;
        }

        [Test] public void A06_HeldAcrossApproachAndSeam()
        {
            var b = Fresh();
            b.Update(1, true);
            b.Update(5.625, true);
            Check(b, 0, 50, -10);
            b.Update(7, false);
            b.Update(7.5, true);
            Check(b, 1, 55, 7.5);
            b = AfterTen();
            b.Update(82.5, true);
            b.Update(84.375, true);
            b.Update(86.2, true);
            Check(b, 11, 100, 82.5);
            b.Update(86.21, false);
            b.Update(86.25, true);
            Check(b, 12, 100, 86.25);
        }

        [Test] public void A07_Gaps()
        {
            var b = Fresh();
            foreach (double t in new[] { -.1, 0, 2, 5.5 }) { b.Update(t, true); b.Update(t + .01, false); }
            b.Update(7.5, false);
            Check(b, 0, 50, -10);
            b.Update(8, false);
            b.Update(10, true);
            b.Update(15, true);
            Check(b, 1, 40, 8);
        }

        [Test] public void A08_StrictExpiry()
        {
            var b = Fresh();
            for (int i = 0; i < 5; i++)
            {
                double t = b.Next + .15;
                b.Update(t, false);
                Assert.AreEqual(i, b.Index);
                b.Update(Step(t, 1), false);
                b.Update(t + .1, true);
                Check(b, i + 1, 40 - 10 * i, Step(t, 1));
            }
        }

        [Test] public void A09_TerminalEarly()
        {
            var b = Fresh();
            b.Update(31, false);
            Check(b, 4, 10, 31);
            b.Update(35.625, true);
            Assert.AreEqual(Result.Defeat, b.Outcome);
            b.Update(36, false);
            b.Update(37.5, true);
            Check(b, 5, 0, 35.625);
        }

        [Test] public void A10_SeamOwnership()
        {
            foreach (double t in new[] { 82.5, 81, 83 })
            {
                var b = AfterTen();
                b.Update(t, t != 83);
                b.Update(84, false);
                Check(b, 11, t == 82.5 ? 100 : 90, t);
                b.Update(84.375, true);
                Check(b, 12, t == 82.5 ? 90 : 80, 84.375);
                Assert.IsFalse(b.Hit);
            }
        }

        [Test] public void A11_FrameGrids()
        {
            foreach (int fps in new[] { 30, 60, 144 })
            foreach (bool hit in new[] { true, false })
            {
                var b = Fresh();
                int index = 0;
                for (int frame = 0; frame <= 90 * fps; frame++)
                {
                    double t = frame / (double)fps;
                    bool tap = hit && b.Open(t);
                    if (index < (hit ? 12 : 5) && (tap || t > b.rules.At(index) + .15)) index++;
                    b.Update(t, tap);
                    if (b.Index != index || b.Player != Math.Min(100, 50 + index * (hit ? 5 : -10)) ||
                        b.Rival + b.Player != 100 || (index > 0 && b.Hit != hit))
                        Assert.Fail($"MODEL {fps} frame {frame}");
                }
                Assert.AreEqual(hit ? Result.Victory : Result.Defeat, b.Outcome);
                Assert.AreEqual(hit ? 12 : 5, b.Index);
            }
        }

        [Test] public void A12_Contract()
        {
            var b = Fresh();
            Assert.AreEqual(4, Rules.TravelBeats);
            Assert.AreEqual(4, Rules.CommitmentLeadBeats);
            Assert.AreEqual(1.875, b.rules.Travel);
            Assert.AreEqual(1.875, b.rules.Lead);
            Assert.AreEqual(7.5, b.Next);
            Assert.IsTrue(b.Open(7.5));
            b.Update(7.5, true);
            Check(b, 1, 55, 7.5);
            Assert.AreEqual(15, b.Next);
            Assert.AreEqual(Result.Playing, b.Outcome);
        }
    }
}
