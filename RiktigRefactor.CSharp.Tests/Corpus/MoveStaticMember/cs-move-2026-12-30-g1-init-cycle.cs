// ATTACK a B
using System;
class A { public static int X = B.Y + 1; public static int /*@a*/F() => X; } class B { public static int Y = A.X + 1; }
class M { static void Main() { Console.WriteLine(A.F()); Console.WriteLine(B.Y); } }
