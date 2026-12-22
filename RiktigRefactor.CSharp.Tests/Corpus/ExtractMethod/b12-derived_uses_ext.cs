// ATTACK sel Foo
using System;
class C { public int M(int x) { return /*[sel*/x + 1/*]sel*/; } }
class D : C { public string Run() => this.Foo(1); }
static class E { public static string Foo(this C c, long x) => "ext"; }
class P { static void Main() { var d = new D(); Console.WriteLine(d.M(1) + d.Run()); } }
