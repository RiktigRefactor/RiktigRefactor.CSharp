// ATTACK a Q
using System; using System.Threading;
class P
{
    public static int /*@a*/Y;
    static void Main() { var t = new Thread(() => { Y = 1; }); t.Start(); t.Join(); Console.WriteLine("m" + Q.X + Y); }
}
class Q { [ThreadStatic] public static int X = 5; }
