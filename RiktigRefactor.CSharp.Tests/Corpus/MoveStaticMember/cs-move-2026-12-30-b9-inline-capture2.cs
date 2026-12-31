// ATTACK a N.Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { N.Z.Go(); Console.WriteLine(P.K); } }
namespace N { class Q { } class Z : Q { [System.Runtime.CompilerServices.InlineArray(K)] struct IA { int e; }
  public static void Go() { unsafe { Console.WriteLine(sizeof(IA)); }; } } }
