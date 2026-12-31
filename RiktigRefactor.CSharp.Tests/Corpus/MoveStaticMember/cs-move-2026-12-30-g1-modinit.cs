// ATTACK a Q
// ATTACK b Q
using System; using System.Runtime.CompilerServices;
class P { [ModuleInitializer] public static void /*@a*/F() => Console.WriteLine("F"); public static void /*@b*/B() => Console.WriteLine("B"); }
class R { [ModuleInitializer] public static void F() { Console.WriteLine("R"); P.B(); } static void Main() { } }
class Q { [ModuleInitializer] public static void G() => Console.WriteLine("G"); }
