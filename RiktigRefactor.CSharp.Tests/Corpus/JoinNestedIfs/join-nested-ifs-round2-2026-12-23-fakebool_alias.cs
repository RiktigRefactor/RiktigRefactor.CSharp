// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using @bool = S;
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
    static void Main()
    {
        var x1 = new @bool(true, "x1"); var x2 = new @bool(true, "x2"); bool p = true;
        /*@a*/if (x1)
        {
            if (x2)
            {
                Console.WriteLine("body");
            }
        }
        /*@b*/if (p)
        {
            if (x2)
            {
                Console.WriteLine("body");
            }
        }
        /*@c*/if (x1)
            if (p)
                Console.WriteLine("body");
    }
}
