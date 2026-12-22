// ATTACK sel Foo
using System;
interface I { string Foo(int x) => "dim"; }
class C : I { public int M(int x) { return /*[sel*/x + 1/*]sel*/; } }
class P { static void Main() { var c = new C(); Console.WriteLine(c.M(1) + ((I)c).Foo(1)); } }
