// ATTACK a T
// ATTACK b R
// ATTACK c T.In
using System;
class S { public static int /*@a*/A(int x) => x + 1; public static int /*@b*/B => 3; public static bool /*@c*/Equals(int a, int b) => a == b + 1; }
struct T { public int F; public class In { public string S() => Equals(1, 1) + ""; } }
record R(int X) { public override string ToString() => "R" + X; }
class P { static void Main() { Console.WriteLine(S.A(1) + S.B); Console.WriteLine(S.Equals(2, 1)); Console.WriteLine(new T.In().S()); Console.WriteLine(new R(1)); } }
