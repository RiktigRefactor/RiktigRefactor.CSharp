// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { public int[] A = new int[5]; }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(new D { A = { [P.K] = 4 } }.A[3]); } }
class Q { }
