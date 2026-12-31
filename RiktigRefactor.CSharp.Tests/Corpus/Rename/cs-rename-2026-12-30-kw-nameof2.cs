// ATTACK a nameof
using System;
class A { protected static string /*@a*/F(object i) => "f" + i; public static string G() => F(1); } class P : A { static void Main() { int x = 1; Console.WriteLine(nameof(x) + G()); } }
