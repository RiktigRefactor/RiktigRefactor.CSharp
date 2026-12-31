// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class D { [System.ComponentModel.DefaultValue(P.K)] public int A; }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(((System.ComponentModel.DefaultValueAttribute)typeof(D).GetFields()[0].GetCustomAttributes(false)[0]).Value); } }
class Q { }
