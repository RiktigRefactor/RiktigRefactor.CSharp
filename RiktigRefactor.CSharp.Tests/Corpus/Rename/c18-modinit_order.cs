// ATTACK a Zed
// ATTACK b Aaa
using System; using System.Runtime.CompilerServices;
class /*@a*/Alpha { [ModuleInitializer] internal static void /*@b*/Init() => Console.WriteLine("Alpha"); }
class Beta { [ModuleInitializer] internal static void Init() => Console.WriteLine("Beta"); }
class P { static void Main() { Console.WriteLine("main"); } }
