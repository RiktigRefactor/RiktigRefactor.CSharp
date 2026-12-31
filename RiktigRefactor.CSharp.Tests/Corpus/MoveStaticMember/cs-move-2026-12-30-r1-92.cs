// ATTACK x1 N2.B --widen-accessibility
// ATTACK x2 N2.C
// ATTACK x3 N1.A --widen-accessibility
// ATTACK x4 N1.A --widen-accessibility
// ATTACK x5 N2.D --widen-accessibility
// ATTACK x6 N2.B
// ATTACK x7 N1.A
// ATTACK x8 N2.C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N1 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::N2.D.F((short)4)); }
  internal new const int /*@x1*/K = 5;
} }
namespace N2 { class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.B.F((short)4)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); T.N = 0; Console.WriteLine(global::N1.A.K); }
  internal new static string /*@x2*/F(int a) => T.L(a, "B.F(int)") + (T.N++ < 40 ? F((short)4) : "");
  public new static string /*@x3*/F(short a) => T.L(a, "B.F(short)") + (T.N++ < 40 ? global::N2.B.F(1) : "");
  internal new static string /*@x4*/G(double a) => T.L(a, "B.G(double)") + (T.N++ < 40 ? F(1) : "");
} }
namespace N2 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.D.G("s")); T.N = 0; Console.WriteLine(global::N2.B.G(1.5)); }
  internal new static string /*@x5*/G(short a) => T.L(a, "C.G(short)");
  internal new static int /*@x6*/K => 52;
} }
namespace N2 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.C.K); T.N = 0; Console.WriteLine(global::N2.B.F((short)4)); T.N = 0; Console.WriteLine(global::N2.B.F(1)); T.N = 0; Console.WriteLine(global::N2.C.G((short)4)); T.N = 0; Console.WriteLine(global::N1.A.K); }
  internal new static string /*@x7*/F(short a) => T.L(a, "D.F(short)") + D.Prv();
  internal new static string /*@x8*/G(string a) => T.L(a, "D.G(string)");
} }
class M { static void Main() { global::N1.A.Run(); global::N2.B.Run(); global::N2.C.Run(); global::N2.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
