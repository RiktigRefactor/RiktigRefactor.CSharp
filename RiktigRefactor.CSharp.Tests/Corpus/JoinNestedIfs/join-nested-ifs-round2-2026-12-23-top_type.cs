// ATTACK a -
using System;
object o = 3; bool a = true;
/*@a*/if (a)
{
    if (o is int t)
    {
        Console.WriteLine(t);
    }
}
Q.M();
class Q { public static void M() { Console.WriteLine(new t().ToString()); Console.WriteLine(typeof(t).Name); } }
class t { public static int V = 5; }
