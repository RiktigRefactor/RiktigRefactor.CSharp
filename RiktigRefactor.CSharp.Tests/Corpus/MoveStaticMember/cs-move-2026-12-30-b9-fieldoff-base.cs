// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)] struct D { [System.Runtime.InteropServices.FieldOffset(P.K * 4)] public int b; }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { unsafe { Console.WriteLine(sizeof(D)); }; } }
class Q { }
