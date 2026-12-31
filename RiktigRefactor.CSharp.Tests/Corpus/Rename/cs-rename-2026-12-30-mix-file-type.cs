// ATTACK a X
using System;
class X { public static string S = "global"; } class P { static void Main() { Console.WriteLine(X.S + B.G()); } }
//// FILE B.cs
file class /*@a*/Q { public static string S = "file"; } class B { public static string G() => X.S + Q.S; }
