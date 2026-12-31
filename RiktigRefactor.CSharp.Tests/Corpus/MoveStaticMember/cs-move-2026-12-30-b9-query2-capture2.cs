// ATTACK a N.Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { N.Z.Go(); Console.WriteLine(P.K); } }
namespace N { class Q { } class Z : Q { 
  public static void Go() { foreach (var q in System.Linq.Enumerable.Select(new[] { 3 }, y => y + K)) Console.WriteLine(q); const int c1 = K + 1, c2 = c1 * K; Console.WriteLine(c2); } } }
