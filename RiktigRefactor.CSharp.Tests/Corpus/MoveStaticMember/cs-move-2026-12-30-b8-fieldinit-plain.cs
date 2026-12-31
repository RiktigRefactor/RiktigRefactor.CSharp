// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { public int V = P.K; public static int W = P.K; }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(new D().V + D.W); } }
class Q { }
