// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }

class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { foreach (var q in System.Linq.Enumerable.Select(new[] { 3 }, y => y + P.K)) Console.WriteLine(q); const int c1 = P.K + 1, c2 = c1 * P.K; Console.WriteLine(c2); } }
class Q { }
