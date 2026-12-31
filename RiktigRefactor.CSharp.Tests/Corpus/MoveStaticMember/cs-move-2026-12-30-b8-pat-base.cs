// ATTACK a Q
using System;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }

class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { object o = 3; Console.WriteLine(o is P.K ? "y" : "n"); Console.WriteLine(o switch { P.K => 1, _ => 2 }); Console.WriteLine((1, 3) is (_, P.K)); Console.WriteLine("abc" is { Length: P.K }); Console.WriteLine(new[] { 3 } is [P.K]); } }
class Q { }
