// ATTACK a A.T
// ATTACK b A.T
// ATTACK c A.T
// ATTACK d Z
using System;
class S { public static int V = 1; public static int /*@a*/M(int V) => V + S.V; public static string /*@b*/Nm() => nameof(V) + nameof(S) + nameof(M); public static int /*@c*/L() { int S = 3; int f(int q) => q + S + V; return f(1); } public static object /*@d*/Th() => new Tp(); }
class Tp { public override string ToString() => "global Tp"; }
namespace A { class S { public static int V = 100; } class T { public static int V = 50; } class Tp { public override string ToString() => "A.Tp"; } }
class Z { class Tp { } }
class P { static void Main() { Console.WriteLine(S.M(2)); Console.WriteLine(S.Nm()); Console.WriteLine(S.L()); Console.WriteLine(S.Th()); } }
