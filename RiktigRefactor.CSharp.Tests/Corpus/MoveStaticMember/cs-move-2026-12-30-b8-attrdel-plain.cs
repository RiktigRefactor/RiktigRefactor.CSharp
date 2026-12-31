// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
[Tag(P.K)] delegate void D();
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)typeof(D).GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
class Q { }
