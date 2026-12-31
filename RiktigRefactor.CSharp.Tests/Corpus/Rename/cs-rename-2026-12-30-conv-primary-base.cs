// ATTACK a x
using System;
class A { protected int /*@a*/F = 9; } class B(int x) : A { public int G() => x + F; public int H = x; }
class P { static void Main() { Console.WriteLine(new B(1).G() + new B(2).H); } }
