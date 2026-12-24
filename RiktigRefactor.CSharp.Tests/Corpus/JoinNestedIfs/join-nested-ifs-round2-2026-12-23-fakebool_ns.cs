// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
namespace N { struct Boolean
{
    public bool V; public string N;
    public Boolean(bool v, string n) { V = v; N = n; }
    public static Boolean operator &(Boolean a, Boolean b) { Console.WriteLine("&" + a.N + b.N); return new Boolean(a.V & b.V, a.N + b.N); }
    public static bool operator true(Boolean a) { Console.WriteLine("true " + a.N); return a.V; }
    public static bool operator false(Boolean a) { Console.WriteLine("false " + a.N); return !a.V; }
} }

class P
{
    static void Main()
    {
        var x1 = new N.Boolean(true, "x1"); var x2 = new N.Boolean(true, "x2"); bool p = true;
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
