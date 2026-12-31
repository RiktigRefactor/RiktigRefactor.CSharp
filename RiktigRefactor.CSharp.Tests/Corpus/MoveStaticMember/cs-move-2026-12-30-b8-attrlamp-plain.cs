// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { public static Delegate X() { Action<int> a = ([Tag(P.K)] int x) => { }; return a; } }
class P { public const int /*@a*/K = 3; static void Main() { Console.WriteLine(((TagAttribute)D.X().Method.GetParameters()[0].GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
class Q { }
