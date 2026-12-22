// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 U
// ATTACK 4 V
//// FILE A.cs
using System;
file static class S { public static string /*@1*/Mm() => "A.S.Mm"; public static string /*@3*/M3() => new FL().ToString()!; public static string /*@4*/M4() => "m4"; }
file class FL { public override string ToString() => "A.FL"; }
file static class T { }
static class Program { static void Main() { Console.WriteLine(S.Mm() + S.M3() + S.M4() + B.Go()); } }
//// FILE B.cs
file static class S { public static string /*@2*/Mm() => "B.S.Mm"; }
file static class T { }
static class B { public static string Go() => S.Mm(); }
static class U { }
file class FL { public override string ToString() => "B.FL"; }
file static class V { }
