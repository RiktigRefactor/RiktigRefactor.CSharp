// ATTACK a N.Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { N.Z.Go(); Console.WriteLine(P.K); } }
namespace N { class Q { } class Z : Q { 
  public static void Go() { object o = 3; Console.WriteLine(o is K ? "y" : "n"); Console.WriteLine(o switch { K => 1, _ => 2 }); Console.WriteLine((1, 3) is (_, K)); Console.WriteLine("abc" is { Length: K }); Console.WriteLine(new[] { 3 } is [K]); } } }
