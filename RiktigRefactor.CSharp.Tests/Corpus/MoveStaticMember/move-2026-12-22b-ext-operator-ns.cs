// ATTACK a N2.Q
// ATTACK b N2.Q
// ATTACK c N2.Q
// ATTACK d N2.Q
// ATTACK e N2.Q
using System;
namespace N0 { public struct O { public int v; } }
namespace N1
{
    using N0;
    public static class NearExt
    {
        extension(O o)
        {
            public static O operator +(O a, O b) { Console.WriteLine("near +"); return a; }
            public int Prop => 1;
            public static int SProp => 1;
            public int Meth() => 1;
        }
        public static int Old(this O o) => 1;
    }
    public class P
    {
        public static void /*@a*/A(O o) { var r = o + o; }
        public static void /*@b*/B(O o) { Console.WriteLine(o.Prop); }
        public static void /*@c*/C() { Console.WriteLine(O.SProp); }
        public static void /*@d*/D(O o) { Console.WriteLine(o.Meth()); }
        public static void /*@e*/E(O o) { Console.WriteLine(o.Old()); }
    }
    class Prog { static void Main() { var o = new O(); P.A(o); P.B(o); P.C(); P.D(o); P.E(o); } }
}
namespace N2 { public class Q { } }
public static class FarExt
{
    extension(N0.O o)
    {
        public static N0.O operator +(N0.O a, N0.O b) { Console.WriteLine("far +"); return a; }
        public int Prop => 100;
        public static int SProp => 100;
        public int Meth() => 100;
    }
    public static int Old(this N0.O o) => 100;
}
