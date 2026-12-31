// ATTACK a Q
// ATTACK b Q
using System;
using System.Runtime.CompilerServices;
class P
{
    [field: ThreadStatic] public static event Action? /*@a*/E;
    [field: ThreadStatic] public static int /*@b*/Auto { get; set; }
    static void Main()
    {
        E += () => Console.WriteLine("main"); Auto = 3;
        var t = new System.Threading.Thread(() => Console.WriteLine((E == null) + " " + Auto)); t.Start(); t.Join();
        E?.Invoke(); Console.WriteLine(Auto);
    }
}
class Q { }
