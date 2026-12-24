// ATTACK a -
using System;
class t { public int V = 3; }
class P
{
    static object o = new t();
    static void Main()
    {
        /*@a*/if (o is t && o is t t && typeof(t) != null) Console.WriteLine(t.V);
    }
}
