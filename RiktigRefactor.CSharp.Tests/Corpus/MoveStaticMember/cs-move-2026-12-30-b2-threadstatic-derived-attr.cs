// ATTACK a Q
using System; using System.Threading;
using TS = System.ThreadStaticAttribute;
class P
{
    public static int Y = 2;
    [TS] public static string /*@a*/X = "five";
    static void Main() { Y = 1; var t = new Thread(() => Console.WriteLine("w" + X)); t.Start(); t.Join(); Console.WriteLine("m" + X + Y); }
}
class Q { }
