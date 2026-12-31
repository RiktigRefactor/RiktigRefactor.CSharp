// ATTACK a Y
// ATTACK b y
using System;
class B(int /*@a*/x) { int Y => 5; public int G() => x + Y; } class C(int y) { int /*@b*/z = 3; public int G() => y * 10 + z; }
class P { static void Main() { Console.WriteLine(new B(1).G()); Console.WriteLine(new C(2).G()); } }
