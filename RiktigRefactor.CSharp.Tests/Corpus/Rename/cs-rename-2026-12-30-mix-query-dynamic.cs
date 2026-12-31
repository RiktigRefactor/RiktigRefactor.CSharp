// ATTACK a V
// ATTACK b w
using System;
using System.Linq;
class C { public int /*@a*/U = 3; } class P { static void Main() { dynamic d = new[] { new C() }; var q = from C /*@b*/c in (C[])d select c.U; Console.WriteLine(q.Sum()); } }
