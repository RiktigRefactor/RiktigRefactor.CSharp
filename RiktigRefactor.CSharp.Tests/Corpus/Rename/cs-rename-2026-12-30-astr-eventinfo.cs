// ATTACK a Ev
using System;
using System.Reflection;
class A { public event Action? /*@a*/E; public void R() => E?.Invoke(); }
class P { static void Main() { var a = new A(); typeof(A).GetEvent("E")!.AddEventHandler(a, (Action)(() => Console.WriteLine("h"))); a.R(); } }
