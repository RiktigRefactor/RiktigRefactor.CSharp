// ATTACK a Q
// ATTACK b P2
using System;
partial class P { public static int /*@a*/F() => G() + K; } partial class P { internal static int G() => 3; internal const int K = 4; static void Main() => Console.WriteLine(F() + Q.Z() + H()); public static int /*@b*/H() => 1; }
//// FILE Q1.cs
using K = System.Int32;
partial class Q { public static K Z() => 1; } partial class P2 { }
//// FILE Q2.cs
using G = System.String;
partial class Q { static G S = ""; } partial class P2 { }
