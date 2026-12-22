// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q
// ATTACK h Q
using System;
using System.Collections.Generic;
class O
{
    O(int x) { Console.WriteLine("private ctor"); }
    public O(long x) { Console.WriteLine("public ctor"); }
    int this[int i] => 1;
    public int this[long i] => 100;
    static string S(int x) => "private S";
    public static string S(long x) => "public S";
    public class P
    {
        public static void /*@a*/A(dynamic d) { var o = new O(d); }
        public static void /*@b*/B(dynamic d) { var o = new O(1L); Console.WriteLine(o[d]); }
        public static void /*@c*/C(dynamic d) { Console.WriteLine(S(d)); }
        public static void /*@d*/D(dynamic d) { if (d) Console.WriteLine("true"); }
        public static void /*@e*/E(dynamic d) { int i = d; Console.WriteLine(i); }
        public static void /*@f*/F(dynamic d) { foreach (var x in d) Console.WriteLine(x); }
        public static void /*@g*/G(dynamic d) { Console.WriteLine(d + 1); }
        public static void /*@h*/H(object o) { Console.WriteLine(((dynamic)o).Length); }
    }
}
class Q { }
class Prog { static void Main() { O.P.A(1); O.P.B(1); O.P.C(1); O.P.D(true); O.P.E(5); O.P.F(new List<int> { 1 }); O.P.G(1); O.P.H("abc"); } }
