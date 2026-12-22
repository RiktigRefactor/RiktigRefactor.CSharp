// ATTACK p4_e0 Extracted
// ATTACK p4_e1 Extracted
// ATTACK p4_e2 Extracted
// ATTACK p4_e3 Extracted
// ATTACK p4_e4 Extracted
// ATTACK p4_sA_0_0 Extracted
// ATTACK p4_sA_0_1 Extracted
// ATTACK p4_sA_0_2 Extracted
// ATTACK p4_sA_0_3 Extracted
// ATTACK p4_sA_10_10 Extracted
// ATTACK p4_sA_10_11 Extracted
// ATTACK p4_sA_10_12 Extracted
// ATTACK p4_sA_10_13 Extracted
// ATTACK p4_sA_11_11 Extracted
// ATTACK p4_sA_11_12 Extracted
// ATTACK p4_sA_11_13 Extracted
// ATTACK p4_sA_11_14 Extracted
// ATTACK p4_sA_12_12 Extracted
// ATTACK p4_sA_12_13 Extracted
// ATTACK p4_sA_12_14 Extracted
// ATTACK p4_sA_12_15 Extracted
// ATTACK p4_sA_13_13 Extracted
// ATTACK p4_sA_13_14 Extracted
// ATTACK p4_sA_13_15 Extracted
// ATTACK p4_sA_13_16 Extracted
// ATTACK p4_sA_14_14 Extracted
// ATTACK p4_sA_14_15 Extracted
// ATTACK p4_sA_14_16 Extracted
// ATTACK p4_sA_15_15 Extracted
// ATTACK p4_sA_15_16 Extracted
// ATTACK p4_sA_16_16 Extracted
// ATTACK p4_sA_1_1 Extracted
// ATTACK p4_sA_1_2 Extracted
// ATTACK p4_sA_1_3 Extracted
// ATTACK p4_sA_1_4 Extracted
// ATTACK p4_sA_2_2 Extracted
// ATTACK p4_sA_2_3 Extracted
// ATTACK p4_sA_2_4 Extracted
// ATTACK p4_sA_2_5 Extracted
// ATTACK p4_sA_3_3 Extracted
// ATTACK p4_sA_3_4 Extracted
// ATTACK p4_sA_3_5 Extracted
// ATTACK p4_sA_3_6 Extracted
// ATTACK p4_sA_4_4 Extracted
// ATTACK p4_sA_4_5 Extracted
// ATTACK p4_sA_4_6 Extracted
// ATTACK p4_sA_4_7 Extracted
// ATTACK p4_sA_5_5 Extracted
// ATTACK p4_sA_5_6 Extracted
// ATTACK p4_sA_5_7 Extracted
// ATTACK p4_sA_5_8 Extracted
// ATTACK p4_sA_6_6 Extracted
// ATTACK p4_sA_6_7 Extracted
// ATTACK p4_sA_6_8 Extracted
// ATTACK p4_sA_6_9 Extracted
// ATTACK p4_sA_7_10 Extracted
// ATTACK p4_sA_7_7 Extracted
// ATTACK p4_sA_7_8 Extracted
// ATTACK p4_sA_7_9 Extracted
// ATTACK p4_sA_8_10 Extracted
// ATTACK p4_sA_8_11 Extracted
// ATTACK p4_sA_8_8 Extracted
// ATTACK p4_sA_8_9 Extracted
// ATTACK p4_sA_9_10 Extracted
// ATTACK p4_sA_9_11 Extracted
// ATTACK p4_sA_9_12 Extracted
// ATTACK p4_sA_9_9 Extracted
// ATTACK p4_sB_0_0 Extracted
// ATTACK p4_sB_0_1 Extracted
// ATTACK p4_sB_0_2 Extracted
// ATTACK p4_sB_0_3 Extracted
// ATTACK p4_sB_1_1 Extracted
// ATTACK p4_sB_1_2 Extracted
// ATTACK p4_sB_1_3 Extracted
// ATTACK p4_sB_1_4 Extracted
// ATTACK p4_sB_2_2 Extracted
// ATTACK p4_sB_2_3 Extracted
// ATTACK p4_sB_2_4 Extracted
// ATTACK p4_sB_2_5 Extracted
// ATTACK p4_sB_3_3 Extracted
// ATTACK p4_sB_3_4 Extracted
// ATTACK p4_sB_3_5 Extracted
// ATTACK p4_sB_3_6 Extracted
// ATTACK p4_sB_4_4 Extracted
// ATTACK p4_sB_4_5 Extracted
// ATTACK p4_sB_4_6 Extracted
// ATTACK p4_sB_5_5 Extracted
// ATTACK p4_sB_5_6 Extracted
// ATTACK p4_sB_6_6 Extracted
// ATTACK p4_sC_0_0 Extracted
// ATTACK p4_sC_0_1 Extracted
// ATTACK p4_sC_0_2 Extracted
// ATTACK p4_sC_0_3 Extracted
// ATTACK p4_sC_1_1 Extracted
// ATTACK p4_sC_1_2 Extracted
// ATTACK p4_sC_1_3 Extracted
// ATTACK p4_sC_1_4 Extracted
// ATTACK p4_sC_2_2 Extracted
// ATTACK p4_sC_2_3 Extracted
// ATTACK p4_sC_2_4 Extracted
// ATTACK p4_sC_2_5 Extracted
// ATTACK p4_sC_3_3 Extracted
// ATTACK p4_sC_3_4 Extracted
// ATTACK p4_sC_3_5 Extracted
// ATTACK p4_sC_3_6 Extracted
// ATTACK p4_sC_4_4 Extracted
// ATTACK p4_sC_4_5 Extracted
// ATTACK p4_sC_4_6 Extracted
// ATTACK p4_sC_4_7 Extracted
// ATTACK p4_sC_5_5 Extracted
// ATTACK p4_sC_5_6 Extracted
// ATTACK p4_sC_5_7 Extracted
// ATTACK p4_sC_6_6 Extracted
// ATTACK p4_sC_6_7 Extracted
// ATTACK p4_sC_7_7 Extracted
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
abstract class Shape { public abstract double Area(); public virtual string Name => GetType().Name; protected int hits; public int Hits => hits; }
sealed class Rect : Shape { public double W, H; public override double Area() { hits++; return W * H; } }
sealed class Circle : Shape { public double R; public override double Area() { hits++; return Math.Round(Math.PI * R * R, 3); } public override string Name => "Circle" + R.ToString(CultureInfo.InvariantCulture); }
record Report(string Title, IReadOnlyList<string> Rows) { public int Width { get; init; } = 10; }
static class Reporter {
    static int calls;
    public static Report Build<T>(IEnumerable<T> shapes, Func<T, bool>? filter, params string[] tags) where T : Shape {
        /*[p4_sA_0_3*//*[p4_sA_0_2*//*[p4_sA_0_1*//*[p4_sA_0_0*/calls++;/*]p4_sA_0_0*/
        /*[p4_sA_1_4*//*[p4_sA_1_3*//*[p4_sA_1_2*//*[p4_sA_1_1*/var rows = new List<string>();/*]p4_sA_1_1*//*]p4_sA_0_1*/
        /*[p4_sA_2_5*//*[p4_sA_2_4*//*[p4_sA_2_3*//*[p4_sA_2_2*/double total = 0, biggest = double.MinValue;/*]p4_sA_2_2*//*]p4_sA_1_2*//*]p4_sA_0_2*/
        /*[p4_sA_3_6*//*[p4_sA_3_5*//*[p4_sA_3_4*//*[p4_sA_3_3*/T? champ = null;/*]p4_sA_3_3*//*]p4_sA_2_3*//*]p4_sA_1_3*//*]p4_sA_0_3*/
        /*[p4_sA_4_7*//*[p4_sA_4_6*//*[p4_sA_4_5*//*[p4_sA_4_4*/int idx = 0;/*]p4_sA_4_4*//*]p4_sA_3_4*//*]p4_sA_2_4*//*]p4_sA_1_4*/
        /*[p4_sA_5_8*//*[p4_sA_5_7*//*[p4_sA_5_6*//*[p4_sA_5_5*/object? boxed = null;/*]p4_sA_5_5*//*]p4_sA_4_5*//*]p4_sA_3_5*//*]p4_sA_2_5*/
        /*[p4_sA_6_9*//*[p4_sA_6_8*//*[p4_sA_6_7*//*[p4_sA_6_6*/foreach (T s in shapes) {
            /*[p4_sB_0_3*//*[p4_sB_0_2*//*[p4_sB_0_1*//*[p4_sB_0_0*/idx++;/*]p4_sB_0_0*/
            if (filter != null && !filter(s)) { rows.Add(idx + ":skip"); continue; }
            /*[p4_sB_1_4*//*[p4_sB_1_3*//*[p4_sB_1_2*//*[p4_sB_1_1*/double a = s.Area();/*]p4_sB_1_1*//*]p4_sB_0_1*/
            /*[p4_sB_2_5*//*[p4_sB_2_4*//*[p4_sB_2_3*//*[p4_sB_2_2*/total += a;/*]p4_sB_2_2*//*]p4_sB_1_2*//*]p4_sB_0_2*/
            /*[p4_sB_3_6*//*[p4_sB_3_5*//*[p4_sB_3_4*//*[p4_sB_3_3*/if (a > biggest) { biggest = a; champ = s; }/*]p4_sB_3_3*//*]p4_sB_2_3*//*]p4_sB_1_3*//*]p4_sB_0_3*/
            /*[p4_sB_4_6*//*[p4_sB_4_5*//*[p4_sB_4_4*/string kind = s switch { Rect { W: var w, H: var h } when w == h => "square", Rect => "rect", Circle c => "circle/" + c.R.ToString(CultureInfo.InvariantCulture), _ => "?" };/*]p4_sB_4_4*//*]p4_sB_3_4*//*]p4_sB_2_4*//*]p4_sB_1_4*/
            /*[p4_sB_5_6*//*[p4_sB_5_5*/rows.Add(/*[p4_e0*/idx + ":" + kind + "=" + a.ToString("F1", CultureInfo.InvariantCulture)/*]p4_e0*/);/*]p4_sB_5_5*//*]p4_sB_4_5*//*]p4_sB_3_5*//*]p4_sB_2_5*/
            /*[p4_sB_6_6*/boxed = /*[p4_e1*/a > 10 ? s : boxed/*]p4_e1*/;/*]p4_sB_6_6*//*]p4_sB_5_6*//*]p4_sB_4_6*//*]p4_sB_3_6*/
        }/*]p4_sA_6_6*//*]p4_sA_5_6*//*]p4_sA_4_6*//*]p4_sA_3_6*/
        /*[p4_sA_7_10*//*[p4_sA_7_9*//*[p4_sA_7_8*//*[p4_sA_7_7*/string title;/*]p4_sA_7_7*//*]p4_sA_6_7*//*]p4_sA_5_7*//*]p4_sA_4_7*/
        /*[p4_sA_8_11*//*[p4_sA_8_10*//*[p4_sA_8_9*//*[p4_sA_8_8*/if (champ is null) title = "empty"; else title = champ.Name + "#" + champ.Hits;/*]p4_sA_8_8*//*]p4_sA_7_8*//*]p4_sA_6_8*//*]p4_sA_5_8*/
        /*[p4_sA_9_12*//*[p4_sA_9_11*//*[p4_sA_9_10*//*[p4_sA_9_9*/int tagLen = 0;/*]p4_sA_9_9*//*]p4_sA_8_9*//*]p4_sA_7_9*//*]p4_sA_6_9*/
        /*[p4_sA_10_13*//*[p4_sA_10_12*//*[p4_sA_10_11*//*[p4_sA_10_10*/foreach (var t in tags) tagLen += t.Length;/*]p4_sA_10_10*//*]p4_sA_9_10*//*]p4_sA_8_10*//*]p4_sA_7_10*/
        /*[p4_sA_11_14*//*[p4_sA_11_13*//*[p4_sA_11_12*//*[p4_sA_11_11*/var width = /*[p4_e2*/Math.Max(title.Length, tagLen) + calls/*]p4_e2*/;/*]p4_sA_11_11*//*]p4_sA_10_11*//*]p4_sA_9_11*//*]p4_sA_8_11*/
        /*[p4_sA_12_15*//*[p4_sA_12_14*//*[p4_sA_12_13*//*[p4_sA_12_12*/var rep = new Report(title, rows) { Width = width };/*]p4_sA_12_12*//*]p4_sA_11_12*//*]p4_sA_10_12*//*]p4_sA_9_12*/
        /*[p4_sA_13_16*//*[p4_sA_13_15*//*[p4_sA_13_14*//*[p4_sA_13_13*/var rep2 = rep with { Title = title.ToUpperInvariant() };/*]p4_sA_13_13*//*]p4_sA_12_13*//*]p4_sA_11_13*//*]p4_sA_10_13*/
        /*[p4_sA_14_16*//*[p4_sA_14_15*//*[p4_sA_14_14*/rows.Add("total=" + total.ToString("F2", CultureInfo.InvariantCulture) + (ReferenceEquals(boxed, champ) ? "*" : ""));/*]p4_sA_14_14*//*]p4_sA_13_14*//*]p4_sA_12_14*//*]p4_sA_11_14*/
        /*[p4_sA_15_16*//*[p4_sA_15_15*/rows.Add(/*[p4_e3*/typeof(T).Name + rep2.Equals(rep) + (rep2.Rows == rep.Rows)/*]p4_e3*/);/*]p4_sA_15_15*//*]p4_sA_14_15*//*]p4_sA_13_15*//*]p4_sA_12_15*/
        /*[p4_sA_16_16*/return rep2;/*]p4_sA_16_16*//*]p4_sA_15_16*//*]p4_sA_14_16*//*]p4_sA_13_16*/
    }
    public static string Render(Report r) {
        /*[p4_sC_0_3*//*[p4_sC_0_2*//*[p4_sC_0_1*//*[p4_sC_0_0*/var sb = new StringBuilder();/*]p4_sC_0_0*/
        /*[p4_sC_1_4*//*[p4_sC_1_3*//*[p4_sC_1_2*//*[p4_sC_1_1*/sb.Append('[').Append(r.Title.PadRight(r.Width, '_')).Append(']');/*]p4_sC_1_1*//*]p4_sC_0_1*/
        /*[p4_sC_2_5*//*[p4_sC_2_4*//*[p4_sC_2_3*//*[p4_sC_2_2*/int n = 0;/*]p4_sC_2_2*//*]p4_sC_1_2*//*]p4_sC_0_2*/
        /*[p4_sC_3_6*//*[p4_sC_3_5*//*[p4_sC_3_4*//*[p4_sC_3_3*/again:
        if (n < r.Rows.Count) { sb.Append(n % 2 == 0 ? " " : "|").Append(r.Rows[n]); n++; goto again; }/*]p4_sC_3_3*//*]p4_sC_2_3*//*]p4_sC_1_3*//*]p4_sC_0_3*/
        /*[p4_sC_4_7*//*[p4_sC_4_6*//*[p4_sC_4_5*//*[p4_sC_4_4*/checked { n = /*[p4_e4*/n * 1000/*]p4_e4*/; }/*]p4_sC_4_4*//*]p4_sC_3_4*//*]p4_sC_2_4*//*]p4_sC_1_4*/
        /*[p4_sC_5_7*//*[p4_sC_5_6*//*[p4_sC_5_5*/unchecked { n += int.MaxValue; n += int.MaxValue; }/*]p4_sC_5_5*//*]p4_sC_4_5*//*]p4_sC_3_5*//*]p4_sC_2_5*/
        /*[p4_sC_6_7*//*[p4_sC_6_6*/sb.Append(" n=").Append(n);/*]p4_sC_6_6*//*]p4_sC_5_6*//*]p4_sC_4_6*//*]p4_sC_3_6*/
        /*[p4_sC_7_7*/return sb.ToString();/*]p4_sC_7_7*//*]p4_sC_6_7*//*]p4_sC_5_7*//*]p4_sC_4_7*/
    }
}
class P { static void Main() {
    var shapes = new List<Shape> { new Rect { W = 2, H = 2 }, new Circle { R = 2 }, new Rect { W = 5, H = 1 } };
    Console.WriteLine(Reporter.Render(Reporter.Build(shapes, null, "a", "bcd")));
    Console.WriteLine(Reporter.Render(Reporter.Build(shapes.OfType<Rect>(), r => r.W > 2)));
    Console.WriteLine(Reporter.Render(Reporter.Build(new Circle[0], null, "longtagvalue-----")));
    Console.WriteLine(shapes.Sum(s => s.Hits));
} }
