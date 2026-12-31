// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
[System.Runtime.CompilerServices.InlineArray(P.K)] struct IA { int e; }
class P { public const int /*@a*/K = 3; static void Main() { unsafe { Console.WriteLine(sizeof(IA)); }; } }
class Q { }
