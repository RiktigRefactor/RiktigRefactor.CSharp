// ATTACK a value
// ATTACK b value
using System;
class C { int /*@a*/f = 3; public int A { get => f; set { f = 2; int /*@b*/z = 9; f += z; } } public int B { set { Console.WriteLine(f + value); } } }
class P { static void Main() { var c = new C(); c.A = 4; c.B = 1; Console.WriteLine(c.A); } }
