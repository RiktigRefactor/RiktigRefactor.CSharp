// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System; using System.Collections.Generic;
class P { public static T /*@a*/Id<T>(T x) where T : notnull => x; public static string /*@b*/N<T>() => typeof(T).Name + P2<T>.C++; public static IEnumerable<T> /*@c*/Rep<T>(T x, int n) { for (int i = 0; i < n; i++) yield return x; } static void Main() { Console.WriteLine(Id(1) + Id<string>("a") + N<int>() + N<int>() + N<P>()); foreach (var s in Rep("a", 2)) Console.WriteLine(s); Func<int, int> f = Id; Console.WriteLine(f(2)); } }
class P2<T> { public static int C; }
class Q { }
