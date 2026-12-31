// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { public const int V = P.K * 2; }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(D.V); } }
class Q { }
