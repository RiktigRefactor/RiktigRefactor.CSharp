// ATTACK a M
using System;
class C { public Func<string> /*@a*/f = () => "f"; } class B { public string M() => "m"; } class D : B { public Func<string> g = () => "g"; }
class P { static void Main() { dynamic d = new D(); Console.WriteLine(d.M()); } }
