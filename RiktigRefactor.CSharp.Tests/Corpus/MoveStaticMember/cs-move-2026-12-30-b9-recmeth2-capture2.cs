// ATTACK a N.Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { N.Z.Go(); Console.WriteLine(P.K); } }
namespace N { class Q { } class Z : Q { [method: Tag(K)] class D(int A) { public int V = A; }
  public static void Go() { Console.WriteLine(((TagAttribute)typeof(D).GetConstructors()[0].GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } } }
