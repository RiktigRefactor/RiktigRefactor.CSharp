// ATTACK a Y
// ATTACK b J
using System;
interface /*@b*/I { int /*@a*/X { get; } } class A : I { int I.X => 1; public int Y => 2; } class P { static void Main() { I i = new A(); Console.WriteLine(i.X + new A().Y * 10); } }
