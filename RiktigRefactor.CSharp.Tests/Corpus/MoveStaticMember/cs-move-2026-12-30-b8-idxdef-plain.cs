// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { public int this[int a, int v = P.K] => v; }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(new D()[1]); } }
class Q { }
