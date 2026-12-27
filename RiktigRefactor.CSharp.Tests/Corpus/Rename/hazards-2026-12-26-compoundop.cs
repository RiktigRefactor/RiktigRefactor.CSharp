// ATTACK a op_AdditionAssignment
// ATTACK b Add
// ATTACK c op_Implicit
using System; using System.Collections; using System.Collections.Generic;
class C : IEnumerable { public int n; public void /*@a*/Plus(int x) => n += 100; public static C operator +(C a, int b) { return new C { n = a.n + b }; } public void Add(object o) => n += 1; public void /*@b*/Put(int o) => n += 50; public IEnumerator GetEnumerator() => null; public static int /*@c*/Conv(C c) => 5; }
class P { static void Main() { var c = new C { 1, 2 }; Console.WriteLine(c.n); c += 1; Console.WriteLine(c.n); dynamic d = c; d += 1; Console.WriteLine(((C)d).n); } }
