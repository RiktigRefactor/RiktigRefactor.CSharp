// ATTACK a -
// ATTACK b -
using System;
struct S
{
    public bool V; public string N;
    public S(bool v, string n) { V = v; N = n; }
    public static S operator &(S a, S b) { Console.WriteLine("&" + a.N + b.N); return new S(a.V & b.V, a.N + b.N); }
    public static bool operator true(S a) { Console.WriteLine("true " + a.N); return a.V; }
    public static bool operator false(S a) { Console.WriteLine("false " + a.N); return !a.V; }
}

class P
{
    static void Go<@bool>(@bool x1, Func<@bool, S> f) where @bool : struct
    {
        bool p = true;
        /*@a*/if (f(x1))
        {
            if (f(x1))
            {
                Console.WriteLine("body");
            }
        }
        /*@b*/if (p)
            if (f(x1))
                Console.WriteLine("body");
    }
    static void Main() { Go(1, i => new S(true, "s")); }
}
