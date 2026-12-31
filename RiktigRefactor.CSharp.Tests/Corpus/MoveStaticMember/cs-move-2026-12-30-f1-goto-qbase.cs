// ATTACK a Q
using System; using System.Reflection;
class P { internal const int K = 5; internal const string S = "p"; internal static int V = 5; internal class N { public override string ToString() => "pN"; } internal static string H(int i) => "pH"; internal enum E : byte { A = 5 } internal class X : Exception { } internal class MarkAttribute : Attribute { }
  public static string /*@a*/F(int i) { switch (i) { case K: return "k"; case 0: goto case K; default: return "d"; } }
}
class M { static object T(ICustomAttributeProvider p) => ((TagAttribute)p.GetCustomAttributes(typeof(TagAttribute), false)[0]).V; static void Main() { var m = (object)0; Console.WriteLine(P.F(0) + P.F(5)); } }
[AttributeUsage(AttributeTargets.All)] class TagAttribute(object v) : Attribute { public object V = v; }
class QB { internal const int K = 6; internal const string S = "q"; internal static int V = 6; internal class N { public override string ToString() => "qN"; } internal static string H(int i) => "qH"; internal enum E : long { A = 6 } internal class X : Exception { } internal class MarkAttribute : Attribute { } } class Q : QB { }
