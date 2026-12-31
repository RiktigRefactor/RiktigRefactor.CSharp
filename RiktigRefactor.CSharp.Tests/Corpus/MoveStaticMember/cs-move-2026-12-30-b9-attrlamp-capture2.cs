// ATTACK a N.Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { N.Z.Go(); Console.WriteLine(P.K); } }
namespace N { class Q { } class Z : Q { class D { public static Delegate X() { Action<int> a = ([Tag(K)] int x) => { }; return a; } }
  public static void Go() { Console.WriteLine(((TagAttribute)D.X().Method.GetParameters()[0].GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } } }
