// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
unsafe struct FB { public fixed byte a[(P.K + 1) * 2], b[5]; }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { unsafe { Console.WriteLine(sizeof(FB)); }; } }
class Q { }
