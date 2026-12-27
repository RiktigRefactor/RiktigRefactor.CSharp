// ATTACK a T
// ATTACK b T
// ATTACK c T
using System;
class S { public static int /*@a*/A(int a) { checked { try { return a + int.MaxValue; } catch (OverflowException) { return -1; } } } public static int /*@b*/B(int a) => a + int.MaxValue; public static double /*@c*/C(float f) => f * 3f; }
class T { }
class P { static void Main() { Console.WriteLine(S.A(1)); Console.WriteLine(S.B(1)); Console.WriteLine(S.C(0.1f)); Console.WriteLine(checked((byte)S.B(int.MinValue + 2))); } }
