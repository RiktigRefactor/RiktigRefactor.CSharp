// ATTACK x1 N2.B
// ATTACK x2 N1.D
// ATTACK x3 A
// ATTACK x4 N2.B --widen-accessibility
// ATTACK x5 N1.D
// ATTACK x6 A
// ATTACK x7 N2.B
// ATTACK x8 A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.H((short)4)); T.N = 0; Console.WriteLine(global::C.F(1.5)); T.N = 0; Console.WriteLine(global::N1.D.H(1.5)); T.N = 0; Console.WriteLine(global::A.H((object)3)); T.N = 0; Console.WriteLine(global::N1.D.H((short)4)); }
  public new static string /*@x1*/H(object a) => T.L(a, "A.H(object)") + (T.N++ < 40 ? global::C.H((object)3) : "");
}
namespace N2 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.F("s")); T.N = 0; Console.WriteLine(global::C.G("s")); T.N = 0; Console.WriteLine(global::C.F(1.5)); T.N = 0; Console.WriteLine(global::C.G("s")); T.N = 0; Console.WriteLine(global::C.F(1.5)); }
  public new static string /*@x2*/F(string a) => T.L(a, "B.F(string)") + (T.N++ < 40 ? global::N2.B.F("s") : "");
} }
class C : global::N2.B { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.H((short)4)); T.N = 0; Console.WriteLine(global::C.G("s")); T.N = 0; Console.WriteLine(global::C.F(1.5)); T.N = 0; Console.WriteLine(global::N1.D.H(1.5)); T.N = 0; Console.WriteLine(global::N2.B.F("s")); }
  public new static string /*@x3*/F(double a) => T.L(a, "C.F(double)") + C.Prv() + (T.N++ < 40 ? global::N1.D.H(1.5) : "");
  public new static string /*@x4*/H(object a) => T.L(a, "C.H(object)") + C.Prv();
  internal new static int /*@x5*/K = 7;
  internal new static string /*@x6*/G(string a) => T.L(a, "C.G(string)");
}
namespace N1 { class D : global::N2.B { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.H((short)4)); T.N = 0; Console.WriteLine(global::A.H((object)3)); T.N = 0; Console.WriteLine(global::C.H((object)3)); T.N = 0; Console.WriteLine(global::C.H((object)3)); T.N = 0; Console.WriteLine(F("s")); }
  internal new static string /*@x7*/H(double a) => T.L(a, "D.H(double)") + (T.N++ < 40 ? global::C.K : "");
  public new static string /*@x8*/H(short a) => T.L(a, "D.H(short)") + (T.N++ < 40 ? global::N1.D.H((short)4) : "");
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
