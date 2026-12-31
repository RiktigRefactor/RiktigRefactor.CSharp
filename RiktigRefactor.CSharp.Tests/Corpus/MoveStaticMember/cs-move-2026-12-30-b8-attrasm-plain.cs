// ATTACK a Q
using System;
[assembly: Tag(P.K)]
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)typeof(D).Assembly.GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
class Q { }
