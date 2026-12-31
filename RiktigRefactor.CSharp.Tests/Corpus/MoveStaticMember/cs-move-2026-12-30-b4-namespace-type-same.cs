// ATTACK a P.P
// ATTACK b P.P
using System;
class R { internal static int Z = 1; public static int /*@a*/F() => Z; public static R /*@b*/G() => new R(); static void Main() { Console.WriteLine(F() + "" + G()); Console.WriteLine(P.P.R.H()); } }
namespace P { class P { public class R { public static string H() => "bad"; } } }
