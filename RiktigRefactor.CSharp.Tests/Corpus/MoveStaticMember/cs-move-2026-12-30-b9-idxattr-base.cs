// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { public int this[[Tag(P.K)] int i] => i; }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)typeof(D).GetProperties()[0].GetIndexParameters()[0].GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
class Q { }
