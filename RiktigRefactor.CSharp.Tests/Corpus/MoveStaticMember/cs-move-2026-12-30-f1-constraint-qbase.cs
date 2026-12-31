// ATTACK a Q
using System; using System.Reflection;
class P { internal const int K = 5; internal const string S = "p"; internal static int V = 5; internal class N { public override string ToString() => "pN"; } internal static string H(int i) => "pH"; internal enum E : byte { A = 5 } internal class X : Exception { } internal class MarkAttribute : Attribute { }
  public static int /*@a*/F<T>(int a) where T : N => a;
}
class M { static object T(ICustomAttributeProvider p) => ((TagAttribute)p.GetCustomAttributes(typeof(TagAttribute), false)[0]).V; static void Main() { var m = ((Func<int, int>)P.F<P.N>).Method; Console.WriteLine(m.GetGenericMethodDefinition().GetGenericArguments()[0].GetGenericParameterConstraints()[0]); } }
[AttributeUsage(AttributeTargets.All)] class TagAttribute(object v) : Attribute { public object V = v; }
class QB { internal const int K = 6; internal const string S = "q"; internal static int V = 6; internal class N { public override string ToString() => "qN"; } internal static string H(int i) => "qH"; internal enum E : long { A = 6 } internal class X : Exception { } internal class MarkAttribute : Attribute { } } class Q : QB { }
