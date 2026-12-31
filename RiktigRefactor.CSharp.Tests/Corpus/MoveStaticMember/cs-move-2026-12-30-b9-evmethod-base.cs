// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { [method: Tag(P.K)] public event Action? A; public void R() => A!(); }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)typeof(D).GetEvents()[0].AddMethod!.GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
class Q { }
