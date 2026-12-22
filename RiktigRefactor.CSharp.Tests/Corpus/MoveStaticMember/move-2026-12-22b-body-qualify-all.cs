// ATTACK a Q
// ATTACK b N.Q2
// ATTACK c Q --widen-accessibility
using System;
using System.Collections.Generic;
using System.Linq;
using L = System.Collections.Generic.List<int>;
using Pt = (int X, int Y);
class BaseP { public static int Inherited = 7; public static int BaseM<T>(T t) => 8; }
class OuterP
{
    public static int OuterS = 9;
    public class P : BaseP
    {
        public static int Rate = 2;
        public const int Limit = 3;
        public static event Action? Ev;
        public enum Kind { A, B }
        public class Inner { public int V = 4; public static int Count = 5; public class Deep<T> { public static int S() => 6; } }
        public struct Box<T> { public T Val; }
        public delegate int Handler(int x);
        public class MyEx : Exception { }
        public static int Make<T>() => 11;
        public static int Prop { get; set; }
        public static int @class = 12;
        static int hidden = 13;
        public static string /*@a*/A(object o, int Rate2 = Limit)
        {
            var sb = new System.Text.StringBuilder();
            int local = Rate + P.Rate + Inherited + OuterS + BaseM(1) + Make<int>() + @class;
            var an = new { Rate, Limit, X = Rate };
            var tup = (Rate, Limit, Named: Rate);
            Pt pt = (1, 2);
            L list = new L { Rate, Limit };
            var d = new Dictionary<string, int> { [nameof(Rate)] = Rate, ["k"] = Limit };
            Inner inner = new Inner { V = Rate };
            Inner[] arr = new Inner[1]; Inner? ni = null; var bx = new Box<Inner> { Val = inner }; List<Inner> li = new();
            Handler h = x => x + Rate;
            Kind k = Kind.B;
            switch (local) { case Limit: sb.Append("limit"); break; case Limit + 1 when Rate > 0: sb.Append("l1"); goto case Limit; default: sb.Append("def"); break; }
            sb.Append(k switch { Kind.A => "A", Kind.B => "B", _ => "?" });
            sb.Append(o is Inner { V: Limit } ? "pat" : "nopat");
            sb.Append(o is Inner ? 1 : 2);
            sb.Append(o is Inner i2 ? i2.V : -1);
            sb.Append((o as Inner)?.V);
            sb.Append(typeof(Inner).Name + typeof(Inner.Deep<int>).Name + default(Kind) + nameof(Inner) + nameof(Rate) + nameof(P.Limit));
            sb.Append(Inner.Count + Inner.Deep<int>.S());
            try { if (local < 0) throw new MyEx(); } catch (MyEx) { }
            Ev += () => { }; Ev -= null;
            Prop++; Prop += Rate; Rate++; ref int r = ref Rate; r += Limit;
            var q = from Rate3 in new[] { 1, 2 } where Rate3 > Rate - 100 select Rate3 + Limit;
            Func<int, int> f = Rate => Rate + 1;
            int Local(int Limit2 = Limit) => Limit2 + Rate;
            sb.Append($"{Rate}{Limit,3}{h(1):X}{q.Sum()}{f(1)}{Local()}{an.Rate}{tup.Rate}{tup.Named}{pt.X}{list.Count}{d.Count}{arr.Length}{ni is null}{bx.Val.V}{li.Count}{Rate2}{local}");
            return sb.ToString();
        }
        public static string /*@b*/B() => Rate + "|" + Limit + "|" + Inherited + "|" + OuterS + "|" + Kind.A + "|" + new Inner().V + "|" + BaseM("s") + "|" + @class;
        public static string /*@c*/C() => hidden + "|" + Rate;
    }
}
class Q { public static int Rate = -1; public const int Limit = -3; public class Inner { } public enum Kind { Z } public static int Inherited = -7; public static int OuterS = -9; }
namespace N { class Q2 { class P { } class OuterP { } class BaseP { } } }
class Prog { static void Main() { Console.WriteLine(OuterP.P.A(new OuterP.P.Inner { V = 3 }) + OuterP.P.A("s", 5) + OuterP.P.B() + OuterP.P.C() + OuterP.P.Rate + OuterP.P.Prop); } }
