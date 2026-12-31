// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { [System.Runtime.CompilerServices.OverloadResolutionPriority(P.K - 4)] public static string X(int a) => "int"; public static string X(object a) => "obj"; }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(D.X(1)); } }
class Q { }
