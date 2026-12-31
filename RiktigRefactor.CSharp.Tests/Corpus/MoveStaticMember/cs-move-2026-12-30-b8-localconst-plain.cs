// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }

class P { public const int /*@a*/K = 3; static void Main() { const int V = P.K; byte b = V; Console.WriteLine(b); } }
class Q { }
