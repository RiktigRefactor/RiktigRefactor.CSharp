// ATTACK a Go
// ATTACK b Go
using System;
static class E { public static string /*@a*/Run(this C c) => "ext" + (c is null); public static string Do(this C c) => "do"; }
class C { public string /*@b*/Walk() => "inst"; public string Go(int x) => "go"; }
class P { static void Main() { C c = new C(); Console.WriteLine(c?.Run()); Console.WriteLine(c.Run()); Func<string> f = c.Run; Console.WriteLine(f()); C n = null; Console.WriteLine(n?.Run() ?? "null"); Console.WriteLine(n.Run()); Console.WriteLine(c.Walk()); } }
