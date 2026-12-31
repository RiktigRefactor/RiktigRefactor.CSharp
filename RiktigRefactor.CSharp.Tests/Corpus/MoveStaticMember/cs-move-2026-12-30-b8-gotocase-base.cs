// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }

class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { int x = 0; switch (x) { case 0: goto case P.K; case P.K: Console.WriteLine("K"); break; case 1: Console.WriteLine("1"); break; }; } }
class Q { }
