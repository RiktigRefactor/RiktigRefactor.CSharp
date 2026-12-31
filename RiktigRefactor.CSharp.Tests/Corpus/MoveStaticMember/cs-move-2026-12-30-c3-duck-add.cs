// ATTACK a Q --widen-accessibility
using System; using System.Collections;
class P : IEnumerable { void Add(int i) => Console.WriteLine("int"); public void Add(object o) => Console.WriteLine("obj"); public IEnumerator GetEnumerator() => null!; public static void /*@a*/F(P p) => p.Add(1); }
class Q { }
class M { static void Main() { _ = new P { 1 }; P p = [2]; P.F(p); } }
