// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D(int a) { public int V = a + P.K; public int W { get; } = P.K; }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(new D(1).V + new D(2).W); } }
class Q { }
