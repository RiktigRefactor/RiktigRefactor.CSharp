// ATTACK a Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { Q.Go(); Console.WriteLine(P.K); } }
class Q { partial class D { [Tag(K)] public partial event Action E; } partial class D { public partial event Action E { add { } remove { } } }
  public static void Go() { Console.WriteLine(((TagAttribute)typeof(D).GetEvents()[0].GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
