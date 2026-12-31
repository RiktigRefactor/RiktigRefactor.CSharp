// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { public int A { get => 1; [param: Tag(P.K)] set { } } }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)typeof(D).GetProperties()[0].SetMethod!.GetParameters()[0].GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
class Q { }
