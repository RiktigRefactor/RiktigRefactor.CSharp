// ATTACK a Dispose
// ATTACK b Finalize2
// ATTACK c get_Item
// ATTACK d Item
// ATTACK e GetHashCode
// ATTACK f Slice
// ATTACK g Length
// ATTACK h Current
using System;
ref struct R { public void /*@a*/Close() => Console.WriteLine("closed"); }
class C { public void /*@b*/Fin() { } public int /*@c*/Get(int i) => i; public string /*@d*/Thing => "thing"; public int this[int i] => i * 10; public int /*@e*/Hash(int q) => 1; public C /*@f*/Cut(int a, int b) => this; public int /*@g*/Size => 3; }
class En { public int /*@h*/Cur => 9; }
class P { static void Main() { var r = new R(); r.Close(); var c = new C(); Console.WriteLine(c.Get(2) + c.Thing + c[2] + c.Size); Console.WriteLine(new En().Cur); Console.WriteLine(c.Cut(1, 2) == c); } }
