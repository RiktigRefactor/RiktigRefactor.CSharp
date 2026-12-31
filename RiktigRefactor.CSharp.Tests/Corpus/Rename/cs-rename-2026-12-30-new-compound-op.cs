// ATTACK a op_AdditionAssignment
using System;
class C { public int V; public static C operator +(C a, C b) => new C { V = 5 }; public void /*@a*/A(C b) => V = 9; }
class P { static void Main() { var c = new C(); c += c; Console.WriteLine(c.V); c.A(c); } }
