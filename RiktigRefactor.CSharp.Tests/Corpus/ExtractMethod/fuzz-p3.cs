// ATTACK p3_e0 Extracted
// ATTACK p3_e1 Extracted
// ATTACK p3_e2 Extracted
// ATTACK p3_e3 Extracted
// ATTACK p3_e4 Extracted
// ATTACK p3_sA_0_0 Extracted
// ATTACK p3_sA_0_1 Extracted
// ATTACK p3_sA_0_2 Extracted
// ATTACK p3_sA_0_3 Extracted
// ATTACK p3_sA_10_10 Extracted
// ATTACK p3_sA_10_11 Extracted
// ATTACK p3_sA_10_12 Extracted
// ATTACK p3_sA_10_13 Extracted
// ATTACK p3_sA_11_11 Extracted
// ATTACK p3_sA_11_12 Extracted
// ATTACK p3_sA_11_13 Extracted
// ATTACK p3_sA_11_14 Extracted
// ATTACK p3_sA_12_12 Extracted
// ATTACK p3_sA_12_13 Extracted
// ATTACK p3_sA_12_14 Extracted
// ATTACK p3_sA_13_13 Extracted
// ATTACK p3_sA_13_14 Extracted
// ATTACK p3_sA_14_14 Extracted
// ATTACK p3_sA_1_1 Extracted
// ATTACK p3_sA_1_2 Extracted
// ATTACK p3_sA_1_3 Extracted
// ATTACK p3_sA_1_4 Extracted
// ATTACK p3_sA_2_2 Extracted
// ATTACK p3_sA_2_3 Extracted
// ATTACK p3_sA_2_4 Extracted
// ATTACK p3_sA_2_5 Extracted
// ATTACK p3_sA_3_3 Extracted
// ATTACK p3_sA_3_4 Extracted
// ATTACK p3_sA_3_5 Extracted
// ATTACK p3_sA_3_6 Extracted
// ATTACK p3_sA_4_4 Extracted
// ATTACK p3_sA_4_5 Extracted
// ATTACK p3_sA_4_6 Extracted
// ATTACK p3_sA_4_7 Extracted
// ATTACK p3_sA_5_5 Extracted
// ATTACK p3_sA_5_6 Extracted
// ATTACK p3_sA_5_7 Extracted
// ATTACK p3_sA_5_8 Extracted
// ATTACK p3_sA_6_6 Extracted
// ATTACK p3_sA_6_7 Extracted
// ATTACK p3_sA_6_8 Extracted
// ATTACK p3_sA_6_9 Extracted
// ATTACK p3_sA_7_10 Extracted
// ATTACK p3_sA_7_7 Extracted
// ATTACK p3_sA_7_8 Extracted
// ATTACK p3_sA_7_9 Extracted
// ATTACK p3_sA_8_10 Extracted
// ATTACK p3_sA_8_11 Extracted
// ATTACK p3_sA_8_8 Extracted
// ATTACK p3_sA_8_9 Extracted
// ATTACK p3_sA_9_10 Extracted
// ATTACK p3_sA_9_11 Extracted
// ATTACK p3_sA_9_12 Extracted
// ATTACK p3_sA_9_9 Extracted
// ATTACK p3_sB_0_0 Extracted
// ATTACK p3_sB_0_1 Extracted
// ATTACK p3_sB_0_2 Extracted
// ATTACK p3_sB_0_3 Extracted
// ATTACK p3_sB_1_1 Extracted
// ATTACK p3_sB_1_2 Extracted
// ATTACK p3_sB_1_3 Extracted
// ATTACK p3_sB_1_4 Extracted
// ATTACK p3_sB_2_2 Extracted
// ATTACK p3_sB_2_3 Extracted
// ATTACK p3_sB_2_4 Extracted
// ATTACK p3_sB_2_5 Extracted
// ATTACK p3_sB_3_3 Extracted
// ATTACK p3_sB_3_4 Extracted
// ATTACK p3_sB_3_5 Extracted
// ATTACK p3_sB_3_6 Extracted
// ATTACK p3_sB_4_4 Extracted
// ATTACK p3_sB_4_5 Extracted
// ATTACK p3_sB_4_6 Extracted
// ATTACK p3_sB_5_5 Extracted
// ATTACK p3_sB_5_6 Extracted
// ATTACK p3_sB_6_6 Extracted
// ATTACK p3_sC_0_0 Extracted
// ATTACK p3_sC_0_1 Extracted
// ATTACK p3_sC_0_2 Extracted
// ATTACK p3_sC_0_3 Extracted
// ATTACK p3_sC_1_1 Extracted
// ATTACK p3_sC_1_2 Extracted
// ATTACK p3_sC_1_3 Extracted
// ATTACK p3_sC_1_4 Extracted
// ATTACK p3_sC_2_2 Extracted
// ATTACK p3_sC_2_3 Extracted
// ATTACK p3_sC_2_4 Extracted
// ATTACK p3_sC_3_3 Extracted
// ATTACK p3_sC_3_4 Extracted
// ATTACK p3_sC_4_4 Extracted
// ATTACK p3_sD_0_0 Extracted
// ATTACK p3_sD_0_1 Extracted
// ATTACK p3_sD_0_2 Extracted
// ATTACK p3_sD_0_3 Extracted
// ATTACK p3_sD_1_1 Extracted
// ATTACK p3_sD_1_2 Extracted
// ATTACK p3_sD_1_3 Extracted
// ATTACK p3_sD_1_4 Extracted
// ATTACK p3_sD_2_2 Extracted
// ATTACK p3_sD_2_3 Extracted
// ATTACK p3_sD_2_4 Extracted
// ATTACK p3_sD_2_5 Extracted
// ATTACK p3_sD_3_3 Extracted
// ATTACK p3_sD_3_4 Extracted
// ATTACK p3_sD_3_5 Extracted
// ATTACK p3_sD_3_6 Extracted
// ATTACK p3_sD_4_4 Extracted
// ATTACK p3_sD_4_5 Extracted
// ATTACK p3_sD_4_6 Extracted
// ATTACK p3_sD_4_7 Extracted
// ATTACK p3_sD_5_5 Extracted
// ATTACK p3_sD_5_6 Extracted
// ATTACK p3_sD_5_7 Extracted
// ATTACK p3_sD_6_6 Extracted
// ATTACK p3_sD_6_7 Extracted
// ATTACK p3_sD_7_7 Extracted
using System;
using System.Collections.Generic;
using System.Linq;
struct Vec { public int X, Y; public Vec(int x, int y) { X = x; Y = y; } public void Scale(int k) { X *= k; Y *= k; } public readonly int Dot(Vec o) => X * o.X + Y * o.Y; public static Vec operator +(Vec a, Vec b) => new Vec(a.X + b.X, a.Y + b.Y); public readonly override string ToString() => "(" + X + "," + Y + ")"; }
struct Body {
    public Vec Pos, Vel; public int Mass; int ticks;
    static int created;
    public Body(int m) { Pos = default; Vel = new Vec(1, 2); Mass = m; ticks = 0; created++; }
    public string Step(int[] forces, ref int energy, out int last) {
        /*[p3_sA_0_3*//*[p3_sA_0_2*//*[p3_sA_0_1*//*[p3_sA_0_0*/last = 0;/*]p3_sA_0_0*/
        /*[p3_sA_1_4*//*[p3_sA_1_3*//*[p3_sA_1_2*//*[p3_sA_1_1*/int acc = 0;/*]p3_sA_1_1*//*]p3_sA_0_1*/
        /*[p3_sA_2_5*//*[p3_sA_2_4*//*[p3_sA_2_3*//*[p3_sA_2_2*/Vec delta = default;/*]p3_sA_2_2*//*]p3_sA_1_2*//*]p3_sA_0_2*/
        /*[p3_sA_3_6*//*[p3_sA_3_5*//*[p3_sA_3_4*//*[p3_sA_3_3*/var notes = new List<string>();/*]p3_sA_3_3*//*]p3_sA_2_3*//*]p3_sA_1_3*//*]p3_sA_0_3*/
        /*[p3_sA_4_7*//*[p3_sA_4_6*//*[p3_sA_4_5*//*[p3_sA_4_4*/for (int i = 0; i < forces.Length; i++) {
            /*[p3_sB_0_3*//*[p3_sB_0_2*//*[p3_sB_0_1*//*[p3_sB_0_0*/int f = forces[i];/*]p3_sB_0_0*/
            if (f == 0) continue;
            /*[p3_sB_1_4*//*[p3_sB_1_3*//*[p3_sB_1_2*//*[p3_sB_1_1*/acc += f / Mass;/*]p3_sB_1_1*//*]p3_sB_0_1*/
            /*[p3_sB_2_5*//*[p3_sB_2_4*//*[p3_sB_2_3*//*[p3_sB_2_2*/delta.X += acc;/*]p3_sB_2_2*//*]p3_sB_1_2*//*]p3_sB_0_2*/
            /*[p3_sB_3_6*//*[p3_sB_3_5*//*[p3_sB_3_4*//*[p3_sB_3_3*/delta.Y -= /*[p3_e0*/f % 3/*]p3_e0*/;/*]p3_sB_3_3*//*]p3_sB_2_3*//*]p3_sB_1_3*//*]p3_sB_0_3*/
            /*[p3_sB_4_6*//*[p3_sB_4_5*//*[p3_sB_4_4*/Vel = Vel + delta;/*]p3_sB_4_4*//*]p3_sB_3_4*//*]p3_sB_2_4*//*]p3_sB_1_4*/
            if (acc > 50) { notes.Add("cap"); break; }
            /*[p3_sB_5_6*//*[p3_sB_5_5*/ticks++;/*]p3_sB_5_5*//*]p3_sB_4_5*//*]p3_sB_3_5*//*]p3_sB_2_5*/
            /*[p3_sB_6_6*/notes.Add(/*[p3_e1*/"t" + ticks + Vel/*]p3_e1*/);/*]p3_sB_6_6*//*]p3_sB_5_6*//*]p3_sB_4_6*//*]p3_sB_3_6*/
        }/*]p3_sA_4_4*//*]p3_sA_3_4*//*]p3_sA_2_4*//*]p3_sA_1_4*/
        /*[p3_sA_5_8*//*[p3_sA_5_7*//*[p3_sA_5_6*//*[p3_sA_5_5*/Pos = Pos + Vel;/*]p3_sA_5_5*//*]p3_sA_4_5*//*]p3_sA_3_5*//*]p3_sA_2_5*/
        /*[p3_sA_6_9*//*[p3_sA_6_8*//*[p3_sA_6_7*//*[p3_sA_6_6*/Vel.Scale(acc >= 0 ? 1 : -1);/*]p3_sA_6_6*//*]p3_sA_5_6*//*]p3_sA_4_6*//*]p3_sA_3_6*/
        /*[p3_sA_7_10*//*[p3_sA_7_9*//*[p3_sA_7_8*//*[p3_sA_7_7*/int e = /*[p3_e2*/Vel.Dot(Vel) * Mass / 2/*]p3_e2*/;/*]p3_sA_7_7*//*]p3_sA_6_7*//*]p3_sA_5_7*//*]p3_sA_4_7*/
        /*[p3_sA_8_11*//*[p3_sA_8_10*//*[p3_sA_8_9*//*[p3_sA_8_8*/energy += e;/*]p3_sA_8_8*//*]p3_sA_7_8*//*]p3_sA_6_8*//*]p3_sA_5_8*/
        /*[p3_sA_9_12*//*[p3_sA_9_11*//*[p3_sA_9_10*//*[p3_sA_9_9*/last = acc;/*]p3_sA_9_9*//*]p3_sA_8_9*//*]p3_sA_7_9*//*]p3_sA_6_9*/
        /*[p3_sA_10_13*//*[p3_sA_10_12*//*[p3_sA_10_11*//*[p3_sA_10_10*/(int q, int r) = Math.DivRem(e, 7);/*]p3_sA_10_10*//*]p3_sA_9_10*//*]p3_sA_8_10*//*]p3_sA_7_10*/
        /*[p3_sA_11_14*//*[p3_sA_11_13*//*[p3_sA_11_12*//*[p3_sA_11_11*/var copy = this;/*]p3_sA_11_11*//*]p3_sA_10_11*//*]p3_sA_9_11*//*]p3_sA_8_11*/
        /*[p3_sA_12_14*//*[p3_sA_12_13*//*[p3_sA_12_12*/copy.Mass = 0;/*]p3_sA_12_12*//*]p3_sA_11_12*//*]p3_sA_10_12*//*]p3_sA_9_12*/
        /*[p3_sA_13_14*//*[p3_sA_13_13*/string tail = q + ":" + r + ":" + copy.Mass + ":" + Mass;/*]p3_sA_13_13*//*]p3_sA_12_13*//*]p3_sA_11_13*//*]p3_sA_10_13*/
        /*[p3_sA_14_14*/return string.Join(",", notes) + "|" + Pos + Vel + "|" + tail + "|" + created;/*]p3_sA_14_14*//*]p3_sA_13_14*//*]p3_sA_12_14*//*]p3_sA_11_14*/
    }
    public readonly string Describe(int pad) {
        /*[p3_sC_0_3*//*[p3_sC_0_2*//*[p3_sC_0_1*//*[p3_sC_0_0*/var p = Pos;/*]p3_sC_0_0*/
        /*[p3_sC_1_4*//*[p3_sC_1_3*//*[p3_sC_1_2*//*[p3_sC_1_1*/p.Scale(pad);/*]p3_sC_1_1*//*]p3_sC_0_1*/
        /*[p3_sC_2_4*//*[p3_sC_2_3*//*[p3_sC_2_2*/int k = /*[p3_e3*/Pos.Dot(Vel) + pad/*]p3_e3*/;/*]p3_sC_2_2*//*]p3_sC_1_2*//*]p3_sC_0_2*/
        /*[p3_sC_3_4*//*[p3_sC_3_3*/string s = p.ToString().PadLeft(pad + 6, '.');/*]p3_sC_3_3*//*]p3_sC_2_3*//*]p3_sC_1_3*//*]p3_sC_0_3*/
        /*[p3_sC_4_4*/return s + k + (ticks > 2 ? "+" : "-");/*]p3_sC_4_4*//*]p3_sC_3_4*//*]p3_sC_2_4*//*]p3_sC_1_4*/
    }
    public static Body Merge(Body a, Body b) {
        /*[p3_sD_0_3*//*[p3_sD_0_2*//*[p3_sD_0_1*//*[p3_sD_0_0*/Body m = new Body(a.Mass + b.Mass);/*]p3_sD_0_0*/
        /*[p3_sD_1_4*//*[p3_sD_1_3*//*[p3_sD_1_2*//*[p3_sD_1_1*/m.Pos = a.Pos + b.Pos;/*]p3_sD_1_1*//*]p3_sD_0_1*/
        /*[p3_sD_2_5*//*[p3_sD_2_4*//*[p3_sD_2_3*//*[p3_sD_2_2*/m.Vel = a.Vel;/*]p3_sD_2_2*//*]p3_sD_1_2*//*]p3_sD_0_2*/
        /*[p3_sD_3_6*//*[p3_sD_3_5*//*[p3_sD_3_4*//*[p3_sD_3_3*/m.Vel.Scale(2);/*]p3_sD_3_3*//*]p3_sD_2_3*//*]p3_sD_1_3*//*]p3_sD_0_3*/
        /*[p3_sD_4_7*//*[p3_sD_4_6*//*[p3_sD_4_5*//*[p3_sD_4_4*/if (m.Mass > 5) { m.ticks = a.ticks + b.ticks; } else { m.ticks = -1; }/*]p3_sD_4_4*//*]p3_sD_3_4*//*]p3_sD_2_4*//*]p3_sD_1_4*/
        /*[p3_sD_5_7*//*[p3_sD_5_6*//*[p3_sD_5_5*/int w = /*[p3_e4*/a.Vel.Dot(b.Vel) - m.ticks/*]p3_e4*/;/*]p3_sD_5_5*//*]p3_sD_4_5*//*]p3_sD_3_5*//*]p3_sD_2_5*/
        /*[p3_sD_6_7*//*[p3_sD_6_6*/m.Mass += w;/*]p3_sD_6_6*//*]p3_sD_5_6*//*]p3_sD_4_6*//*]p3_sD_3_6*/
        /*[p3_sD_7_7*/return m;/*]p3_sD_7_7*//*]p3_sD_6_7*//*]p3_sD_5_7*//*]p3_sD_4_7*/
    }
}
class P { static void Main() {
    var b = new Body(2); int en = 0;
    Console.WriteLine(b.Step(new[] { 4, 0, 9, -3 }, ref en, out int l1) + " " + en + " " + l1);
    Console.WriteLine(b.Step(new[] { 200, 5 }, ref en, out int l2) + " " + en + " " + l2);
    Console.WriteLine(b.Describe(3));
    var c = new Body(5); c.Step(new[] { 10, 10, 10 }, ref en, out _);
    var m = Body.Merge(b, c); Console.WriteLine(m.Describe(1) + m.Mass + " " + en);
    try { default(Body).Step(new[] { 1 }, ref en, out _); } catch (DivideByZeroException) { Console.WriteLine("div0 " + en); }
} }
