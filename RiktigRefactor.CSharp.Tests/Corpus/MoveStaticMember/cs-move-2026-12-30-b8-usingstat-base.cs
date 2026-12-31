// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }

class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(Convert.ToInt32(P.K)); for (int i = P.K; i < P.K + 1; i++) Console.WriteLine(i); } }
class Q { }
