// ATTACK a F
using System;
class A { public static string F = "A"; } class B : A { public class C { public string G() => F; } protected static string /*@a*/Z = "B"; }
class P { static void Main() { Console.WriteLine(new B.C().G()); } }
