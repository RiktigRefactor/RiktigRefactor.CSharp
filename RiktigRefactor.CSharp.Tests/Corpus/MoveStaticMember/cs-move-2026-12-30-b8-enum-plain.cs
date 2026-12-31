// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
enum E { A = P.K }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine((int)E.A); } }
class Q { }
