// ATTACK x1 N2.B --widen-accessibility
// ATTACK x2 N2.B
// ATTACK x3 N2.B
// ATTACK x4 C --widen-accessibility
// ATTACK x5 N1.A
// ATTACK x6 N1.A --widen-accessibility
// ATTACK x7 N1.D
// ATTACK x8 N1.D
// ATTACK x9 N2.B --widen-accessibility
// ATTACK x10 C --widen-accessibility
// ATTACK x11 C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(global::N2.B.G("s")); T.N = 0; Console.WriteLine(global::N2.B.K); }
  internal new static string /*@x1*/G(string a) => T.L(a, "A.G(string)");
  internal new static string /*@x2*/F(short a) => T.L(a, "A.F(short)") + (T.N++ < 40 ? global::N1.D.G("s") : "");
  internal new static string /*@x3*/H(int a) => T.L(a, "A.H(int)") + A.Prv() + (T.N++ < 40 ? global::N1.A.F((short)4) : "");
  internal new static string /*@x4*/F(string a) => T.L(a, "A.F(string)") + (T.N++ < 40 ? global::N1.D.G("s") : "");
} }
namespace N2 { class B : global::N1.A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(F((short)4)); T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::N1.A.G("s")); T.N = 0; Console.WriteLine(G("s")); T.N = 0; Console.WriteLine(global::N1.D.K); }
  internal new static string /*@x5*/H(int a) => T.L(a, "B.H(int)") + B.Prv() + (T.N++ < 40 ? global::N1.A.F((short)4) : "");
  public new static int /*@x6*/K => 51;
  public new static string /*@x7*/G(string a) => T.L(a, "B.G(string)");
} }
class C : global::N2.B { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G("s")); T.N = 0; Console.WriteLine(global::N1.D.G("s")); T.N = 0; Console.WriteLine(G(2L)); T.N = 0; Console.WriteLine(H(1)); T.N = 0; Console.WriteLine(global::C.G((object)3)); }
  internal new static string /*@x8*/G(object a) => T.L(a, "C.G(object)") + C.Prv() + (T.N++ < 40 ? global::C.G((object)3) : "");
  public new static string /*@x9*/G(long a) => T.L(a, "C.G(long)") + (T.N++ < 40 ? global::N1.D.G("s") : "");
}
namespace N1 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.A.F((short)4)); T.N = 0; Console.WriteLine(global::N1.A.F((short)4)); T.N = 0; Console.WriteLine(global::C.G(2L)); T.N = 0; Console.WriteLine(global::C.G((object)3)); T.N = 0; Console.WriteLine(global::N1.A.H(1)); }
  internal new const int /*@x10*/K = 8;
  public new static string /*@x11*/G(string a) => T.L(a, "D.G(string)") + (T.N++ < 40 ? global::C.G(2L) : "");
} }
class M { static void Main() { global::N1.A.Run(); global::N2.B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
