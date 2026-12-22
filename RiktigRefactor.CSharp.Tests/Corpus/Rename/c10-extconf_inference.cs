// ATTACK a Pick
// ATTACK b Same
using System.Collections.Generic;
class C { public string Pick(object a) => "inst"; public string Same<T>(T a) => "inst"; }
static class X { public static string /*@a*/Choose<T>(this T x, T y) => typeof(T).Name; public static string /*@b*/Alike<T>(this T x, IEnumerable<T> ys) => typeof(T).Name; }
class D : C { }
class P { static void Main() { C c = new D(); var d = new D(); System.Console.WriteLine(c.Choose(d) + d.Choose(c) + d.Alike(new List<C>()) + c.Alike(new[] { d })); } }
