// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
[Tag(1, N = P.K)] class D { }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)typeof(D).GetCustomAttributes(false)[^1]).N); } }
class Q { }
