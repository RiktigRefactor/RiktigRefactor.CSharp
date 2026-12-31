// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System; using System.Threading;
class P
{
    public static int /*@a*/Y { get; set; }
    public static event Action? /*@b*/E;
    public static int /*@c*/Z { get => field; set => field = value; } = 1;
    static void Fire() { }
    static void Main() { var t = new Thread(() => { Y = 1; E += Fire; Z = 2; }); t.Start(); t.Join(); Console.WriteLine("m" + Q.X + Y); }
}
class Q { [field: ThreadStatic] public static int X { get; set; } = 5; }
