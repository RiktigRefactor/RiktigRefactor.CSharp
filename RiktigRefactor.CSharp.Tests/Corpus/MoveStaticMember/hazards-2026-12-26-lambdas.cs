// ATTACK a T
// ATTACK b T
// ATTACK c T
// ATTACK d T
using System; using System.Linq;
class S { public static Func<int,int> /*@a*/A() => x => x + 1; public static Action /*@b*/B() => Static; static public void Static() { } public static Func<int> /*@c*/C(int k) { int L() => k; return L; } public static Func<int,int> Z() => x => x + 2; public static bool /*@d*/D() => A() == A(); }
class T { public static Func<int,int> Y() => x => x + 3; }
class P { static void Main() { Console.WriteLine(ReferenceEquals(S.A().Target, S.Z().Target)); Console.WriteLine(ReferenceEquals(S.A().Target, T.Y().Target)); Console.WriteLine(ReferenceEquals(S.B(), S.B())); Console.WriteLine(S.C(1)()); Console.WriteLine(S.D()); } }
