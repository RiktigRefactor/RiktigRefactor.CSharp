// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
static class D { extension([Tag(P.K)] int i) { public int Tr => i; } }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(2.Tr); } }
class Q { }
