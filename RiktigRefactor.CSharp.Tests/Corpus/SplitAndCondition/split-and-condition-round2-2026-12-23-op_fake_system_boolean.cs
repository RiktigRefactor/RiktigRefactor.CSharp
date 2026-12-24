// ATTACK a -
using System;
namespace Mine
{
    public struct Boolean
    {
        public bool V; public string N;
        public Boolean(bool v, string n) { V = v; N = n; }
        public static bool operator true(Boolean w) { Console.Write("T" + w.N + " "); return w.V; }
        public static bool operator false(Boolean w) { Console.Write("F" + w.N + " "); return !w.V; }
        public static Boolean operator &(Boolean a, Boolean b) { Console.Write("& "); return new Boolean(a.V & b.V, a.N + b.N); }
    }
}
namespace App
{
    using Mine;
    using @bool = Mine.Boolean;
    class P
    {
        static Boolean A(bool v) => new Boolean(v, "a");
        static @bool B(bool v) => new @bool(v, "b");
        static void Main()
        {
            foreach (var f in new[] { true, false })
            foreach (var g in new[] { true, false })
            {
                /*@a*/if (A(f) && B(g)) Console.Write("body ");
                Console.WriteLine();
            }
        }
    }
}
