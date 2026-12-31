// ATTACK c Dispose
using System;
class E { public En GetEnumerator() => new(); } class En { int i; public int Current => i; public bool MoveNext() => i++ < 1; public void /*@c*/Z() => Console.WriteLine("z"); }
class P { static void Main() { foreach (var x in new E()) Console.WriteLine(x); } }
