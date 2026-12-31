// ATTACK x1 B
// ATTACK x2 B
// ATTACK x3 C --widen-accessibility
// ATTACK x4 B
// ATTACK x5 B
// ATTACK x6 D --widen-accessibility
// ATTACK x7 C --widen-accessibility
#pragma warning disable
using System; using N1; using N2;
class T { public static int N; public static string L(object a, string s) => s + a; }
class A { static new string Prv() => "Ap"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.G((short)4)); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::C.G(1.5)); T.N = 0; Console.WriteLine(global::B.G("s")); T.N = 0; Console.WriteLine(global::B.G("s")); }
  internal new static string /*@x1*/H(string a) => T.L(a, "A.H(string)");
  public new static string /*@x2*/F(long a) => T.L(a, "A.F(long)");
}
class B { static new string Prv() => "Bp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::D.K); T.N = 0; Console.WriteLine(global::C.G(1.5)); T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(global::C.G((short)4)); }
  internal new static string /*@x3*/G(string a) => T.L(a, "B.G(string)");
}
class C { internal static new string Prv() => "Cp"; public new static void Run() { T.N = 0; Console.WriteLine(global::C.G((short)4)); T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(global::C.G(1.5)); T.N = 0; Console.WriteLine(global::C.G((short)4)); T.N = 0; Console.WriteLine(global::A.F(2L)); }
  internal new const int /*@x4*/K = 7;
  internal new static string /*@x5*/G(short a) => T.L(a, "C.G(short)") + C.Prv();
  public new static string /*@x6*/G(double a) => T.L(a, "C.G(double)");
}
class D { static new string Prv() => "Dp"; public new static void Run() { T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(global::A.H("s")); T.N = 0; Console.WriteLine(global::C.G(1.5)); T.N = 0; Console.WriteLine(global::C.K); T.N = 0; Console.WriteLine(global::B.G("s")); }
  internal new static int /*@x7*/K => 53;
}
class M { static void Main() { global::A.Run(); global::B.Run(); global::C.Run(); global::D.Run(); } }
namespace N1 { class E1 { } } namespace N2 { class E2 { } }
