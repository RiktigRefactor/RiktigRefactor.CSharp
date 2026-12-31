// ATTACK a N.Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { N.Z.Go(); Console.WriteLine(P.K); } }
namespace N { class Q { } class Z : Q { class D { [System.Runtime.CompilerServices.OverloadResolutionPriority(K - 4)] public static string X(int a) => "int"; public static string X(object a) => "obj"; }
  public static void Go() { Console.WriteLine(D.X(1)); } } }
