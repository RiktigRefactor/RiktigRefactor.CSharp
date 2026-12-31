// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { public static int X([System.Runtime.InteropServices.Optional, System.Runtime.InteropServices.DefaultParameterValue(P.K)] int a) => a; }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(D.X()); } }
class Q { }
