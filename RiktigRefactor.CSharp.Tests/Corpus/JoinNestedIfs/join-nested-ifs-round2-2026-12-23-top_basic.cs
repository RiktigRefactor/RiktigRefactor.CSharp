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
class Q { static int t = 5; public static void M() { t = 6; Console.WriteLine(t); } }
