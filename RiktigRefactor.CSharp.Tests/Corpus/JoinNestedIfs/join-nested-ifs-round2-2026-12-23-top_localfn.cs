// ATTACK a -
// ATTACK b -
using System;
object o = 3; bool a = true;
/*@a*/if (a)
{
    if (o is int t)
    {
        Console.WriteLine(t);
    }
}
LF();
static void LF() { Console.WriteLine(Holder.t); }
/*@b*/if (a)
    if (o is string args2)
        Console.WriteLine(args2);
Console.WriteLine(args.Length);
static class Holder { public static int t = 5; }
