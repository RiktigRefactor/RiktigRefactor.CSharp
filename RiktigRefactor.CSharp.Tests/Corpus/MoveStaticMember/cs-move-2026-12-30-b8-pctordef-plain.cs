// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D(int z = P.K) { public int V = z; }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(new D().V); } }
class Q { }
