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
//// FILE Other.cs
using System;
using static Holder;
class Q { public static void M() { t = 6; Console.WriteLine(t); } }
static class Holder { public static int t = 5; }
