// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }

class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Span<int> s = stackalloc int[P.K] { 1, 2, 3 }; Console.WriteLine(s.Length); var a = new int[P.K, P.K]; Console.WriteLine(a.Length); var b = new int[P.K] { 1, 2, 3 }; Console.WriteLine(b.Length); } }
class Q { }
