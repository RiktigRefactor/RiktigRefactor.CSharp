// ATTACK a Main
// ATTACK b args
// ATTACK c args
// ATTACK d Program
// ATTACK e Main
using System;
int /*@b*/count = args.Length;
Console.WriteLine("top " + count + Q.Len(new string[2]) + H.v);
/*@e*/local();
static void local() { Console.WriteLine("local"); }
class Q
{
    static void /*@a*/Run() { Console.WriteLine("Q.Run"); }
    public static int Len(string[] /*@c*/a) => a.Length;
}
class /*@d*/H { public static int v = 5; }
