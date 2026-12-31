// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
partial class D { public int V; public partial D(int a = P.K); } partial class D { public partial D(int a) { V = a; } }
class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(new D().V); } }
class Q { }
