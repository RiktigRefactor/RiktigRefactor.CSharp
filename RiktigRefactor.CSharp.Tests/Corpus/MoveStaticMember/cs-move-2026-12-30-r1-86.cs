// ATTACK x1 N1.C --widen-accessibility
// ATTACK x2 N1.C --widen-accessibility
// ATTACK x3 N2.D --widen-accessibility
// ATTACK x4 N1.C
// ATTACK x5 N2.B --widen-accessibility
// ATTACK x6 N2.B
// ATTACK x7 N2.D
// ATTACK x8 A --widen-accessibility
// ATTACK x9 N2.B --widen-accessibility
// ATTACK x10 A
// ATTACK x11 N1.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.K); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N1.C.H("s")); T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::N1.C.K); }
  internal new static int /*@x1*/K => 50;
  internal new static string /*@x2*/F(string a) => T.L(a, "A.F(string)") + (T.N++ < 40 ? global::N1.C.G("s") : "");
}
namespace N2 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.C.H("s")); T.N = 0; Console.WriteLine(global::A.F("s")); T.N = 0; Console.WriteLine(global::N1.C.H(1)); T.N = 0; Console.WriteLine(global::N2.B.G((object)3)); T.N = 0; Console.WriteLine(global::N1.C.K); }
  internal new static string /*@x3*/G(object a) => T.L(a, "B.G(object)") + B.Prv() + (T.N++ < 40 ? G((object)3) : "");
  public new static string /*@x4*/F(long a) => T.L(a, "B.F(long)") + B.Prv();
} }
namespace N1 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.F("s")); T.N = 0; Console.WriteLine(global::A.F("s")); T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::N2.D.K); T.N = 0; Console.WriteLine(global::N1.C.K); }
  public new static string /*@x5*/H(int a) => T.L(a, "C.H(int)") + C.Prv() + (T.N++ < 40 ? global::N2.B.G((object)3) : "");
  internal new const int /*@x6*/K = 7;
  internal new static string /*@x7*/H(string a) => T.L(a, "C.H(string)") + (T.N++ < 40 ? global::A.F("s") : "");
  internal new static string /*@x8*/G(string a) => T.L(a, "C.G(string)") + C.Prv() + (T.N++ < 40 ? global::N1.C.H(1) : "");
} }
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.G((object)3)); T.N = 0; Console.WriteLine(global::N1.C.G("s")); T.N = 0; Console.WriteLine(global::A.F("s")); T.N = 0; Console.WriteLine(global::N2.D.G(2L)); T.N = 0; Console.WriteLine(global::N2.D.G(2L)); }
  public new static int /*@x9*/K = 8;
  public new static string /*@x10*/G(long a) => T.L(a, "D.G(long)") + (T.N++ < 40 ? global::N1.C.H(1) : "");
  internal new static string /*@x11*/F(string a) => T.L(a, "D.F(string)") + D.Prv();
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::N1.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
