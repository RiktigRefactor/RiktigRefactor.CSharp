// ATTACK a System.Threading.Monitor
using System;
class P
{
    public static void /*@a*/Enter(object o, ref bool t) { Console.WriteLine("Enter2"); t = true; }
    static void Main() { lock ("x") { Console.WriteLine("in"); } bool b = false; Enter("x", ref b); }
}
namespace System.Threading { public static class Monitor { public static void Enter(object o) { Console.WriteLine("Enter1"); } public static void Exit(object o) { Console.WriteLine("Exit"); } } }
