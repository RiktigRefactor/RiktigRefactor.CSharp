// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }

class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { unsafe { int* p = stackalloc int[9]; p[P.K] = 6; Console.WriteLine(p[P.K] + *(p + P.K)); }; } }
class Q { }
