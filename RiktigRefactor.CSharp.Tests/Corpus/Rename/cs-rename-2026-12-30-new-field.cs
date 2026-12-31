// ATTACK a field
// ATTACK b field
using System;
class C { int /*@a*/f = 3; public int A { get { return f; } set { f = value; } } public int B { get { int /*@b*/z = 5; return z; } } }
class P { static void Main() { var c = new C(); c.A = 4; Console.WriteLine(c.A + c.B); } }
