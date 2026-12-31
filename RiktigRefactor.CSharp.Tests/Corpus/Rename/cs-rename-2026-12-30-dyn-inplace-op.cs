// ATTACK a op_AdditionAssignment
// ATTACK b op_IncrementAssignment
using System;
class C { public int V; public static C operator +(C a, C b) => new C { V = 9 }; public void /*@a*/Add(C b) => V = 1; public static C operator ++(C a) => new C { V = 7 }; public void /*@b*/Inc() => V = 2; }
class P { static void Main() { dynamic d = new C(); d += new C(); Console.WriteLine(d.V); d++; Console.WriteLine(d.V); C c = new C(); c += new C(); Console.WriteLine(c.V); } }
