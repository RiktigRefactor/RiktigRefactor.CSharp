// ATTACK x1 N1.C
// ATTACK x2 N1.C
// ATTACK x3 N1.C
// ATTACK x4 N1.D --widen-accessibility
// ATTACK x5 N2.A --widen-accessibility
// ATTACK x6 N1.B
// ATTACK x7 N1.C --widen-accessibility
// ATTACK x8 N1.C --widen-accessibility
// ATTACK x9 N2.A --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
namespace N2 { class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.F(1.5)); T.N = 0; Console.WriteLine(global::N1.B.G((object)3)); T.N = 0; Console.WriteLine(global::N1.D.F(1.5)); T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N1.B.G((short)4)); }
  internal new static string /*@x1*/H(short a) => T.L(a, "A.H(short)") + A.Prv();
  internal new static int /*@x2*/K => 50;
  internal new static string /*@x3*/F(long a) => T.L(a, "A.F(long)");
} }
namespace N1 { class B : global::N2.A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.B.G((object)3)); T.N = 0; Console.WriteLine(G((object)3)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N1.D.F(1.5)); T.N = 0; Console.WriteLine(global::N1.D.F(1.5)); }
  public new static string /*@x4*/G(short a) => T.L(a, "B.G(short)") + (T.N++ < 40 ? global::N1.D.G((short)4) : "");
  internal new static string /*@x5*/G(object a) => T.L(a, "B.G(object)") + (T.N++ < 40 ? global::N1.B.G((object)3) : "");
} }
namespace N1 { class C { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N2.A.K); T.N = 0; Console.WriteLine(global::N1.B.G((short)4)); T.N = 0; Console.WriteLine(global::N1.B.G((short)4)); T.N = 0; Console.WriteLine(global::N1.D.G((short)4)); T.N = 0; Console.WriteLine(global::N1.C.F((object)3)); }
  internal new static string /*@x6*/F(object a) => T.L(a, "C.F(object)") + (T.N++ < 40 ? global::N1.B.G((short)4) : "");
} }
namespace N1 { class D : global::N1.C { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(G((short)4)); T.N = 0; Console.WriteLine(F((object)3)); T.N = 0; Console.WriteLine(global::N1.B.G((short)4)); T.N = 0; Console.WriteLine(global::N1.D.K); T.N = 0; Console.WriteLine(global::N2.A.K); }
  public new static string /*@x7*/F(double a) => T.L(a, "D.F(double)") + (T.N++ < 40 ? global::N1.D.K : "");
  public new static int /*@x8*/K => 53;
  public new static string /*@x9*/G(short a) => T.L(a, "D.G(short)") + (T.N++ < 40 ? global::N1.D.G((short)4) : "");
} }
class M { static void Main() { global::N2.A.Run(); global::N1.B.Run(); global::N1.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
