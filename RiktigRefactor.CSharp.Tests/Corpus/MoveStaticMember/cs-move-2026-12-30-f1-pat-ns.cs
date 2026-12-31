// ATTACK a Z.Y.Q
using System; using System.Reflection;
class P { internal const int K = 5; internal const string S = "p"; internal static int V = 5; internal class N { public override string ToString() => "pN"; } internal static string H(int i) => "pH"; internal enum E : byte { A = 5 } internal class X : Exception { } internal class MarkAttribute : Attribute { }
  public static string /*@a*/F(object i) => i is K ? "k" : i is N ? "n" : i is E.A ? "e" : "no";
}
class M { static object T(ICustomAttributeProvider p) => ((TagAttribute)p.GetCustomAttributes(typeof(TagAttribute), false)[0]).V; static void Main() { var m = (object)0; Console.WriteLine(P.F(5) + P.F(6) + P.F(new P.N()) + P.F(P.E.A)); } }
[AttributeUsage(AttributeTargets.All)] class TagAttribute(object v) : Attribute { public object V = v; }
namespace Z { class N { } class X : Exception { } class MarkAttribute : Attribute { } enum E { A } class P { public const int K = 6; public class N { } } class TagAttribute(object v) : Attribute { public object V = v; } namespace Y { class Q { } } }
