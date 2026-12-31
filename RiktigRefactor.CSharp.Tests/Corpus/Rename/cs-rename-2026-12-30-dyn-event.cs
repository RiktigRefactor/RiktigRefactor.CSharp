// ATTACK a E
using System;
class C { public event Action? /*@a*/Ev; public Action? E2; public void R() => Ev?.Invoke(); }
class P { static void Main() { dynamic d = new C(); d.Ev += (Action)(() => Console.WriteLine("h")); d.R(); } }
