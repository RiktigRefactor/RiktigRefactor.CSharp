// ATTACK a Q
using System; using System.IO;
class P { public static string /*@a*/F(string s) { using var r = new StringReader(s); int n = 0; again: if (n++ < 3) goto again; for (int i = 0; i < 2; i++) { if (i == 1) continue; n += i; } try { return r.ReadLine() + n; } finally { Console.WriteLine("f"); } } static void Main() => Console.WriteLine(F("q")); }
class Q { static int n = 5; static string r = "z"; public static void T() => Console.WriteLine(n + r); }
