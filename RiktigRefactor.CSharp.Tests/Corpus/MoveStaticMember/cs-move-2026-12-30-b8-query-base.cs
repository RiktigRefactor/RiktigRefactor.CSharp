// ATTACK a Q
using System; using System.Linq;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }

class PB { public const int K = 4; }
class P : PB { public new const int /*@a*/K = 3; static void Main() { Console.WriteLine(System.Linq.Enumerable.Count(from x in new[] { 3 } where x == P.K select x)); } }
class Q { }
