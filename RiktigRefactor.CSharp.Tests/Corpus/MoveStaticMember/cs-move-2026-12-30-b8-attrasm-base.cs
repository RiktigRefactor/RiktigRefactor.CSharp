// ATTACK a Q
using System;
[assembly: Tag(P.K)]
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)typeof(D).Assembly.GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
class Q { }
