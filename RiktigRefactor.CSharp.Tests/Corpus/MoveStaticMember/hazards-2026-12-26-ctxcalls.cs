// ATTACK a T
// ATTACK b T
// ATTACK c T
// ATTACK d N.T
using System; using System.Runtime.CompilerServices;
class S { public static string /*@a*/A() => C(); static string Cx([CallerMemberName] string m = "") => m; public static string C([CallerFilePath] string p = "", [CallerMemberName] string m = "") => m; public static int /*@b*/B(int a, params int[] r) => a + r.Length; public static T2 /*@c*/G<T2>(T2 x) where T2 : struct => x; public static string /*@d*/N1() => Who.Am; }
class T { static string C() => "hidden"; }
class Who { public static string Am = "global"; }
namespace N { class T { } class Who { public static string Am = "N"; } }
class P { static void Main() { Console.WriteLine(S.A()); Console.WriteLine(S.B(1, 2, 3)); Console.WriteLine(S.G(3)); Console.WriteLine(S.N1()); } }
