// ATTACK a W
// ATTACK b W
using System;
class P { static void Main() { Console.WriteLine(A.V + B.G()); } }
//// FILE A.cs
file class Q { public static int W = 7; } class A { public static int /*@a*/V = 1; }
//// FILE B.cs
file class /*@b*/Q { public static int V = 9; } class B { public static int G() => Q.V; }
