// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }

class P { public const int /*@a*/K = 3; static void Main() { Span<int> s = stackalloc int[P.K]; Console.WriteLine(s.Length); } }
class Q { }
