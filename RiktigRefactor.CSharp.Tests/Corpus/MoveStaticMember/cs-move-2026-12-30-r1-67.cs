// ATTACK x1 N1.C
// ATTACK x2 N1.D --widen-accessibility
// ATTACK x3 A --widen-accessibility
// ATTACK x4 N1.D --widen-accessibility
// ATTACK x5 N1.D --widen-accessibility
// ATTACK x6 N1.C --widen-accessibility
// ATTACK x7 A
// ATTACK x8 B --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { internal static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G(2L)); T.N = 0; Console.WriteLine(global::N1.C.F("s")); T.N = 0; Console.WriteLine(global::N1.C.F("s")); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); T.N = 0; Console.WriteLine(global::A.F((short)4)); }
  internal new static string /*@x1*/F(short a) => T.L(a, "A.F(short)");
  public new static string /*@x2*/G(object a) => T.L(a, "A.G(object)") + A.Prv();
}
class B : global::A { internal static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G("s")); T.N = 0; Console.WriteLine(global::N1.D.G("s")); T.N = 0; Console.WriteLine(global::A.G((object)3)); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); }
  internal new static string /*@x3*/G(string a) => T.L(a, "B.G(string)") + B.Prv() + (T.N++ < 40 ? global::B.G("s") : "");
}
namespace N1 { class C : global::A { static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(G((object)3)); T.N = 0; Console.WriteLine(global::A.F((short)4)); T.N = 0; Console.WriteLine(F("s")); T.N = 0; Console.WriteLine(global::A.G((object)3)); T.N = 0; Console.WriteLine(global::N1.D.G("s")); }
  public new static string /*@x4*/F(short a) => T.L(a, "C.F(short)") + C.Prv();
  public new static string /*@x5*/F(string a) => T.L(a, "C.F(string)") + (T.N++ < 40 ? global::N1.D.F("s") : "");
} }
namespace N1 { class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::N1.D.G(2L)); T.N = 0; Console.WriteLine(global::N1.C.F((short)4)); T.N = 0; Console.WriteLine(global::N1.D.G("s")); T.N = 0; Console.WriteLine(global::B.G("s")); T.N = 0; Console.WriteLine(global::N1.D.G("s")); }
  public new static string /*@x6*/G(string a) => T.L(a, "D.G(string)");
  public new static string /*@x7*/F(string a) => T.L(a, "D.F(string)") + (T.N++ < 40 ? global::A.G((object)3) : "");
  internal new static string /*@x8*/G(long a) => T.L(a, "D.G(long)") + D.Prv() + (T.N++ < 40 ? global::N1.C.F((short)4) : "");
} }
class M { static void Main() { global::A.Run(); global::B.Run(); global::N1.C.Run(); global::N1.D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
