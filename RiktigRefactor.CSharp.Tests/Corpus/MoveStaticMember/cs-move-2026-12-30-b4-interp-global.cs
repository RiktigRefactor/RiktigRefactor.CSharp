// ATTACK a Q
// ATTACK b Q
using System;
class P { public static int /*@a*/X = 5; public static string /*@b*/F(string s = "q") => s; static void Main() { int Q = 3; Console.WriteLine($"{X} {X:d3} {X,4} {F($"{X}")} {(X > 3 ? X : Q)}"); Console.WriteLine($@"{X}{F()}"); Console.WriteLine($$"""{{X}}{{F("z")}}"""); FormattableString f = $"{X}{Q}"; Console.WriteLine(f.Format); } }
class Q { }
