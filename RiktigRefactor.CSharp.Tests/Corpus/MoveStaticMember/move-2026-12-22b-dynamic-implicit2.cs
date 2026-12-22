// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
using System;
using System.Collections;
class O : IEnumerable
{
    void Add(int x) => Console.WriteLine("private Add");
    public void Add(long x) => Console.WriteLine("public Add");
    public IEnumerator GetEnumerator() { yield break; }
    int this[int i] { get => 0; set => Console.WriteLine("private indexer"); }
    public int this[long i] { get => 0; set => Console.WriteLine("public indexer"); }
    public class P
    {
        public static void /*@a*/A(dynamic d) { var o = new O { d }; }
        public static void /*@b*/B(dynamic d) { var o = new O { [d] = 1 }; }
        public static void /*@c*/C(dynamic d) { Action<int> a = x => Console.WriteLine("del"); a(d); }
        public static void /*@d*/D(object x) { var o = new O { (dynamic)x }; }
        public static void /*@e*/E(dynamic d) { var o = new O(); o[d] += 1; }
    }
}
class Q { }
class Prog { static void Main() { O.P.A(1); O.P.B(1); O.P.C(1); O.P.D(1); O.P.E(1); } }
