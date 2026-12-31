// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { public int X { get; init => field = value * P.K; } }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(new D { X = 2 }.X); } }
class Q { }
