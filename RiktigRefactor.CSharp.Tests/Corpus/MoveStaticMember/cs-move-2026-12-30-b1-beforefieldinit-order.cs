// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
class P
{
    static int X = Log.W("P.X");
    public static int /*@a*/F() { Console.WriteLine("F"); return X; }
    public static int /*@b*/G() => 1;
    public static int /*@c*/K;
    static void Main() { Console.WriteLine("M"); F(); G(); K = 1; Console.WriteLine(Q.Y); }
}
class Q { public static int Y = Log.W("Q.Y"); }
class Log { public static int W(string s) { Console.WriteLine(s); return 1; } }
