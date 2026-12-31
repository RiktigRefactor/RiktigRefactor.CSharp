// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { public int V; public D(int v) { V = v; } public D() : this(P.K) { } }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(new D().V); } }
class Q { }
