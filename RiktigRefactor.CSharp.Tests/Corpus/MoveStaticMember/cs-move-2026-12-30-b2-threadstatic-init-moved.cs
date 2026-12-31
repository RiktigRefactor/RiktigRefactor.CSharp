// ATTACK a Q
using System; using System.Threading;
class P
{
    public static int Y;
    [ThreadStatic] public static int /*@a*/X = 5;
    static void Main() { Y = 1; var t = new Thread(() => Console.WriteLine("w" + X)); t.Start(); t.Join(); Console.WriteLine("m" + X + Y); }
}
class Q { }
