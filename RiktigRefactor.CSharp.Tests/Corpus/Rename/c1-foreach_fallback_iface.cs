// ATTACK a Step
// ATTACK b Cur
// ATTACK c Enum
using System.Collections; using System.Collections.Generic;
class E { int i; public int /*@b*/Current => i; public bool /*@a*/MoveNext() => ++i < 3; }
class C : IEnumerable<int> { public E /*@c*/GetEnumerator() => new E(); IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 100; } IEnumerator IEnumerable.GetEnumerator() { yield return 200; } }
class P { static void Main() { foreach (var x in new C()) System.Console.WriteLine(x); } }
