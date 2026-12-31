// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
/// <summary><see cref="P.K"/></summary>
class D { }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(P.K); } }
class Q { }
