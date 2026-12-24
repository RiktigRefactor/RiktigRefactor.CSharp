// ATTACK a -
using System;
class t { public static bool S = true; public int V = 3; }
class P
{
    static object o = new t();
    static void Main()
    {
        /*@a*/if (global::t.S && o is t t) Console.WriteLine(t.V);
    }
}
