// ATTACK a -
#pragma warning disable CS0436
using System;
namespace System
{
    public struct Boolean
    {
        public int V; public string N;
        public Boolean(int v, string n) { V = v; N = n; }
        public static bool operator true(Boolean w) { Console.Write("T" + w.N + " "); return w.V != 0; }
        public static bool operator false(Boolean w) { Console.Write("F" + w.N + " "); return w.V == 0; }
        public static Boolean operator &(Boolean a, Boolean b) { Console.Write("& "); return new Boolean(a.V & b.V, a.N + b.N); }
    }
}
class P
{
    static System.Boolean A(int v) => new System.Boolean(v, "a");
    static System.Boolean B(int v) => new System.Boolean(v, "b");
    static void Main()
    {
        foreach (var f in new[] { 1, 0 })
        foreach (var g in new[] { 1, 0 })
        {
            /*@a*/if (A(f) && B(g)) Console.Write("body ");
            Console.WriteLine();
        }
    }
}
