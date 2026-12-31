// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
[Tag(1, N = P.K)] class D { }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)typeof(D).GetCustomAttributes(false)[^1]).N); } }
class Q { }
