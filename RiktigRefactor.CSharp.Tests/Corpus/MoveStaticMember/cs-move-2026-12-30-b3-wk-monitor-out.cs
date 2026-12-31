// ATTACK a Q
using System;
class P
{
    static void Main() { lock ("x") { Console.WriteLine("in"); } }
}
class Q { }
namespace System.Threading { public static class Monitor { public static void /*@a*/Enter(object o, ref bool t) { Console.WriteLine("Enter2"); t = true; } public static void Enter(object o) { Console.WriteLine("Enter1"); } public static void Exit(object o) { Console.WriteLine("Exit"); } } }
