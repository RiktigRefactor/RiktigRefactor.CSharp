// ATTACK a Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { Q.Go(); Console.WriteLine(P.K); } }
class Q { partial class D { public partial int X(int a); } partial class D { [Tag(K)] public partial int X([Tag(K)] int a) => a; }
  public static void Go() { Console.WriteLine(((TagAttribute)typeof(D).GetMethod("X")!.GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
