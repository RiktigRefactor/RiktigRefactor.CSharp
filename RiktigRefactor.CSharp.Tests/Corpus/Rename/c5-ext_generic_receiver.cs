// ATTACK a U
// ATTACK b src
// ATTACK c First2
using System.Collections.Generic;
static class E { extension</*@a*/T>(IEnumerable<T> /*@b*/source) where T : notnull { public T /*@c*/Head { get { foreach (var x in source) return x; throw null!; } } public IEnumerable<U> Map<U>(System.Func<T, U> f) { foreach (var x in source) yield return f(x); } } }
class P { static void Main() { var a = new[] { 3, 4 }; System.Console.WriteLine(a.Head + string.Join(",", a.Map(x => x + 1)) + E.get_Head(source: a)); } }
