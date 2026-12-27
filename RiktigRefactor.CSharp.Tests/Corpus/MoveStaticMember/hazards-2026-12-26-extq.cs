// ATTACK a T
// ATTACK b T
// ATTACK c T
using System; using System.Collections.Generic; using System.Linq;
static class S { public static IEnumerable<int> /*@a*/Where(this IEnumerable<int> s, Func<int, bool> p) { Console.WriteLine("mine"); return Enumerable.Where(s, p); } public static string /*@b*/Join2(this string a, params string[] b) => a + b.Length; public static T2 /*@c*/Also<T2>(this T2 t, Action<T2> a) { a(t); return t; } }
static class T { public static string Join2(this object a, string b) => "obj"; }
class P { static void Main() { Console.WriteLine((from x in (IEnumerable<int>)new[] { 1, 2 } where x > 1 select x).First()); Console.WriteLine("a".Join2("b")); Console.WriteLine(3.Also(x => Console.WriteLine(x))); } }
