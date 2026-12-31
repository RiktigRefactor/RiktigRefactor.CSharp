// ATTACK a Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { Q.Go(); Console.WriteLine(P.K); } }
class Q { class D { public static int X([System.Runtime.InteropServices.Optional, System.Runtime.InteropServices.DefaultParameterValue(K)] int a) => a; }
  public static void Go() { Console.WriteLine(D.X()); } }
