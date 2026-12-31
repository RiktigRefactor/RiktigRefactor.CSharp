// ATTACK x1 N2.B --widen-accessibility
// ATTACK x2 N2.D --widen-accessibility
// ATTACK x3 C --widen-accessibility
// ATTACK x4 N2.B --widen-accessibility
// ATTACK x5 C
// ATTACK x6 A
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(G("s")); }
  public new static string /*@x1*/G(long a) => T.L(a, "A.G(long)") + (T.N++ < 40 ? global::N2.D.H(1.5) : "");
  public new static string /*@x2*/G(string a) => T.L(a, "A.G(string)") + (T.N++ < 40 ? G(2L) : "");
}
namespace N2 { class B { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); T.N = 0; Console.WriteLine(global::N2.D.H(1.5)); T.N = 0; Console.WriteLine(global::A.G(2L)); T.N = 0; Console.WriteLine(global::N2.B.K); }
  public new const int /*@x3*/K = 6;
} }
class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.K); T.N = 0; Console.WriteLine(global::A.G("s")); T.N = 0; Console.WriteLine(global::A.G(2L)); T.N = 0; Console.WriteLine(global::N2.D.H(1.5)); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); }
  internal new static int /*@x4*/K => 52;
}
namespace N2 { class D { internal static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.G(2L)); T.N = 0; Console.WriteLine(global::A.G("s")); T.N = 0; Console.WriteLine(global::A.G(2L)); T.N = 0; Console.WriteLine(global::N2.D.G(1.5)); T.N = 0; Console.WriteLine(global::N2.D.H(1.5)); }
  public new static string /*@x5*/G(double a) => T.L(a, "D.G(double)") + (T.N++ < 40 ? global::N2.D.H(1.5) : "");
  public new static string /*@x6*/H(double a) => T.L(a, "D.H(double)") + (T.N++ < 40 ? global::N2.D.H(1.5) : "");
} }
class M { static void Main() { global::A.Run(); global::N2.B.Run(); global::C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
