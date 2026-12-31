// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
partial class D { public partial int X(int a); } partial class D { [Tag(P.K)] public partial int X([Tag(P.K)] int a) => a; }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)typeof(D).GetMethod("X")!.GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
class Q { }
