// ATTACK a T
// ATTACK b T
// ATTACK c T
// ATTACK d T
using System;
class S { public static int /*@a*/A { get; set; } = 3; public static int /*@b*/B { get => field; set => field = value + 1; } public static readonly string /*@c*/C = "x" + "y"; public static event Action /*@d*/E; public static bool HasE() => E != null; }
class T { public const int K = 4; }
class P { static void Main() { S.A++; S.B = 4; Console.WriteLine(S.A + S.B + S.C); S.E += () => { }; Console.WriteLine(S.HasE()); } }
