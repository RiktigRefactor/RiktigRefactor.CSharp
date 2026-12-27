// ATTACK a T
// ATTACK b T
// ATTACK c T
using System; using System.Collections.Generic; using System.Linq;
class S { public static int Z = 4; public static string /*@a*/A(int k) => $"{k:x}{Z}{(k > 1 ? "a" : "b")}"; public static IEnumerable<int> /*@b*/Q(int[] a) => from x in a let y = x * Z where y > 4 orderby y descending select y + Z; public static (int Q, int Z) /*@c*/Tup() { var (a, b) = (Z, Z + 1); return (a, Z); } }
class T { public static int Z = 9; public static int k = 8; }
class P { static void Main() { Console.WriteLine(S.A(2)); Console.WriteLine(string.Join(",", S.Q(new[] { 1, 2, 3 }))); Console.WriteLine(S.Tup().Z + T.Z); } }
