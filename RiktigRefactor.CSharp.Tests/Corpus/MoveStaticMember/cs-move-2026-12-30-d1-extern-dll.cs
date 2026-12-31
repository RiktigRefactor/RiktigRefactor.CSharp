// ATTACK a Q
// ATTACK b Q
using System; using System.Runtime.InteropServices;
class P { [DllImport("libc", EntryPoint = "abs")] public static extern int /*@a*/F(int x); [DllImport("libc")] public static extern int /*@b*/abs(int x); static void Main() => Console.WriteLine(F(-2) + abs(-3)); }
class Q { }
