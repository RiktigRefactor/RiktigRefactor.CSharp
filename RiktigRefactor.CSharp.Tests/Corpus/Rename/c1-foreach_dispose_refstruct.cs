// ATTACK a Cleanup
// ATTACK b Dispose
ref struct E { int i; public int Current => i; public bool MoveNext() => ++i < 3; public void /*@a*/Dispose() { System.Console.WriteLine("disposed"); } }
ref struct E2 { int i; public int Current => i; public bool MoveNext() => ++i < 3; public void /*@b*/Close() { System.Console.WriteLine("closed"); } }
class C { public E GetEnumerator() => new E(); }
class C2 { public E2 GetEnumerator() => new E2(); }
class P { static void Main() { foreach (var x in new C()) System.Console.WriteLine(x); foreach (var x in new C2()) System.Console.WriteLine(x); } }
