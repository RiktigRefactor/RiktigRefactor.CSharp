// ATTACK sel Foo
using System;
interface I<T> { string Foo(T x) => "dim"; }
class C<T> : I<T> { public int M(int x) { return /*[sel*/x + 1/*]sel*/; } }
class P { static void Main() { var c = new C<int>(); Console.WriteLine(c.M(1) + ((I<int>)c).Foo(1)); } }
