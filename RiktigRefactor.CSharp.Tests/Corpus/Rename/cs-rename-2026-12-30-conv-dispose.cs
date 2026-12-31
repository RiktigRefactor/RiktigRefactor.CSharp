// ATTACK a Dispose
// ATTACK b Dd
// ATTACK c Dispose
using System;
ref struct A { public void /*@a*/D() => Console.WriteLine("d"); } ref struct B { public void /*@b*/Dispose() => Console.WriteLine("b"); }
class E { public En GetEnumerator() => new(); } ref struct En { int i; public int Current => i; public bool MoveNext() => i++ < 1; public void /*@c*/Z() => Console.WriteLine("z"); }
class P { static void Main() { using (new B()) { } new A().D(); foreach (var x in new E()) Console.WriteLine(x); } }
