// ATTACK a Q
using System; using static CC;
[AttributeUsage(AttributeTargets.All)] class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
class CC { public const int K = 4; }
class P { public const int /*@a*/K = 3; static void Main() { Q.Go(); Console.WriteLine(P.K); } }
class Q { class D { [System.ComponentModel.DefaultValue(K)] public int A; }
  public static void Go() { Console.WriteLine(((System.ComponentModel.DefaultValueAttribute)typeof(D).GetFields()[0].GetCustomAttributes(false)[0]).Value); } }
