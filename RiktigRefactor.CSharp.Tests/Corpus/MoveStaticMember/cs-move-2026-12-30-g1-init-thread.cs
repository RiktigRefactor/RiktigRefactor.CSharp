// ATTACK a Q
// ATTACK b Q
using System; using System.Threading;
class P { internal static readonly int Tid = Environment.CurrentManagedThreadId; public static bool /*@a*/F() => Tid == Environment.CurrentManagedThreadId; public static int /*@b*/G() => 3; static void Main() { var t = new Thread(() => { G(); F(); }); t.Start(); t.Join(); Console.WriteLine(F()); } }
class Q { internal static readonly int Tid = 1; }
