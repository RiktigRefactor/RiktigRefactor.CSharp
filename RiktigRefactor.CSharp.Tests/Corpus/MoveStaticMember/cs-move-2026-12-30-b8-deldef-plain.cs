// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
delegate int D(int v = P.K);
class P { public const int /*@a*/K = 3; static void Main() { D d = v => v; Console.WriteLine(d()); } }
class Q { }
