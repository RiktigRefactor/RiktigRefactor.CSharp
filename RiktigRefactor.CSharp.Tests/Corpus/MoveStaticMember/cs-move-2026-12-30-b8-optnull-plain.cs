// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { public static int X(int? v = P.K, long w = P.K) => (int)(v! + w); }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(D.X()); } }
class Q { }
