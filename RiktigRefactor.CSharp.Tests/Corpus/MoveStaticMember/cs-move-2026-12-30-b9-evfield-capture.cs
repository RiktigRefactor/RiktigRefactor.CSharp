// ATTACK a Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { Q.Go(); Console.WriteLine(P.K); } }
class Q { class D { [field: Tag(K)] public event Action? A; public void R() => A!(); }
  public static void Go() { Console.WriteLine(((TagAttribute)typeof(D).GetFields((System.Reflection.BindingFlags)(-1))[0].GetCustomAttributes(typeof(TagAttribute), false)[0]).V); } }
