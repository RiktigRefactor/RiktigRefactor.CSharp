// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
using System;
class B(int q) { public int Q = q; }
class C(int a, int b) : B(a) { int sum = a + b; public int M() => /*[a*/a + sum/*]a*/; public void Up() { /*[b*/a++; b = a * 2;/*]b*/ } public int X => /*[c*/a * b/*]c*/; }
class P { static void Main() { var c = new C(1, 2); Console.WriteLine(c.M()); c.Up(); Console.WriteLine(c.X + c.M()); } }
