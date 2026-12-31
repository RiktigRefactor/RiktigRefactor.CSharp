// ATTACK a N.Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { N.Z.Go(); Console.WriteLine(P.K); } }
namespace N { class Q { } class Z : Q { 
  public static void Go() { int x = 0; switch (x) { case 0: goto case K; case K: Console.WriteLine("K"); break; case 1: Console.WriteLine("1"); break; }; } } }
