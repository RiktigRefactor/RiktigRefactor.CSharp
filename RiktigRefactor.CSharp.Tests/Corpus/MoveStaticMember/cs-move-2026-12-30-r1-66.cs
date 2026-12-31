// ATTACK x1 N1.B --widen-accessibility
// ATTACK x2 D --widen-accessibility
// ATTACK x3 N1.C --widen-accessibility
// ATTACK x4 N1.C --widen-accessibility
// ATTACK x5 D --widen-accessibility
// ATTACK x6 D
// ATTACK x7 A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::N1.B.G("s")); T.N = 0; Console.WriteLine(global::D.F((short)4)); T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(K); }
  public new const int /*@x1*/K = 5;
  internal new static string /*@x2*/F(short a) => T.L(a, "A.F(short)") + A.Prv() + (T.N++ < 40 ? global::D.F((short)4) : "");
}
namespace N1 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.F((short)4)); T.N = 0; Console.WriteLine(global::N1.C.K); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(F(1.5)); }
  public new static string /*@x3*/G(string a) => T.L(a, "B.G(string)") + (T.N++ < 40 ? global::A.K : "");
  public new static int /*@x4*/K => 51;
  public new static string /*@x5*/F(double a) => T.L(a, "B.F(double)") + (T.N++ < 40 ? global::D.F((short)4) : "");
} }
namespace N1 { class C : global::N1.B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::D.F((short)4)); T.N = 0; Console.WriteLine(K); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::A.K); }
  public new static int /*@x6*/K = 7;
} }
class D : global::N1.C { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.F(1.5)); T.N = 0; Console.WriteLine(F(1.5)); T.N = 0; Console.WriteLine(global::N1.B.K); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(G("s")); }
  internal new static string /*@x7*/F(short a) => T.L(a, "D.F(short)") + D.Prv();
}
class M { static void Main() { global::A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
