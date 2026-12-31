// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { [return: Tag(P.K)] public static void X() { } }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)((Action)D.X).Method.ReturnTypeCustomAttributes.GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
class Q { }
