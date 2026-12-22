// ATTACK a Describe
// ATTACK b ToString
// ATTACK c Equals
// ATTACK d CompareTo
using System;
interface IDesc { string /*@a*/Info(); }
struct S : IDesc, IComparable<S> { public int v; public string Info() => "S" + v++; public string /*@b*/Text() => "text"; public bool /*@c*/Same(S o) => true; public int /*@d*/Cmp(S o) => 0; public int CompareTo(S o) => 1; }
class P { static string G<T>(T t) where T : IDesc => t.Info() + t.Info() + t.ToString() + t.Equals(t); static void Main() { var s = new S(); Console.WriteLine(G(s) + s.Info() + s.Text() + s.Same(s) + s.Cmp(s) + Comparer<S>.Default.Compare(s, s) + s.Equals(s)); } }
class Comparer<T> { public static System.Collections.Generic.Comparer<T> Default => System.Collections.Generic.Comparer<T>.Default; }
