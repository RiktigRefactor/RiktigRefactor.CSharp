// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System; using System.Linq; using System.Linq.Expressions;
class P { internal static int Z = 2; public static int /*@a*/F(int[] a) => a.Where(x => x > 1).Select(x => x * Z).Sum(); public static Func<int> /*@b*/Cnt() { int c = 0; return () => c++; } public static Expression<Func<int, int>> /*@c*/Ex() => x => x + 1; public static int /*@d*/L(int n) { return A(n); int A(int k) => k <= 0 ? n : A(k - 1); }
 static void Main() { Console.WriteLine(F([1, 2, 3])); var c = Cnt(); c(); Console.WriteLine(c() + " " + Ex() + L(3)); } }
class Q { }
