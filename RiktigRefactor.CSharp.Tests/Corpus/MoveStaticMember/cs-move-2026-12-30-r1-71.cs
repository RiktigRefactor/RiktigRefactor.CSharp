// ATTACK x1 N2.C
// ATTACK x2 N2.B --widen-accessibility
// ATTACK x3 N2.C --widen-accessibility
// ATTACK x4 N2.C --widen-accessibility
// ATTACK x5 D --widen-accessibility
// ATTACK x6 N1.A --widen-accessibility
// ATTACK x7 N2.C --widen-accessibility
// ATTACK x8 N2.C --widen-accessibility
// ATTACK x9 N2.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F(2L)); T.N = 0; Console.WriteLine(global::D.H("s")); T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::N1.A.F(2L)); }
  public new static string /*@x1*/F(long a) => T.L(a, "A.F(long)") + A.Prv() + (T.N++ < 40 ? global::D.H("s") : "");
  internal new static string /*@x2*/F(double a) => T.L(a, "A.F(double)") + A.Prv() + (T.N++ < 40 ? global::N1.A.F(1.5) : "");
  internal new static string /*@x3*/G(double a) => T.L(a, "A.G(double)") + A.Prv() + (T.N++ < 40 ? global::N2.B.H("s") : "");
} }
namespace N2 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.F("s")); T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::D.G(2L)); T.N = 0; Console.WriteLine(global::N2.C.H((short)4)); T.N = 0; Console.WriteLine(global::D.F("s")); }
  internal new static string /*@x4*/H(string a) => T.L(a, "B.H(string)");
} }
namespace N2 { class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::D.G(2L)); T.N = 0; Console.WriteLine(global::N1.A.G(1.5)); T.N = 0; Console.WriteLine(global::D.H("s")); T.N = 0; Console.WriteLine(global::N1.A.G(1.5)); T.N = 0; Console.WriteLine(global::N2.B.H("s")); }
  public new static string /*@x5*/H(short a) => T.L(a, "C.H(short)") + C.Prv() + (T.N++ < 40 ? global::D.H("s") : "");
  public new static string /*@x6*/G(int a) => T.L(a, "C.G(int)") + (T.N++ < 40 ? global::N1.A.G(1.5) : "");
} }
class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G(1)); T.N = 0; Console.WriteLine(global::N1.A.G(1.5)); T.N = 0; Console.WriteLine(global::N1.A.G(1.5)); T.N = 0; Console.WriteLine(global::N1.A.F(2L)); T.N = 0; Console.WriteLine(global::N1.A.F(2L)); }
  internal new static string /*@x7*/F(string a) => T.L(a, "D.F(string)") + (T.N++ < 40 ? global::D.F("s") : "");
  internal new static string /*@x8*/G(long a) => T.L(a, "D.G(long)") + (T.N++ < 40 ? global::N2.C.H((short)4) : "");
  public new static string /*@x9*/H(string a) => T.L(a, "D.H(string)") + (T.N++ < 40 ? global::N2.C.G(1) : "");
}
class M { static void Main() { global::N1.A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
