// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
record D([property: Tag(P.K)] int A);
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)typeof(D).GetProperties((System.Reflection.BindingFlags)20)[0].GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
class Q { }
