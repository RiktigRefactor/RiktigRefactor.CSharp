// ATTACK a M
using System;
class C { public class /*@a*/T { } public string M() => "m"; } class D : C { }
class P { static void Main() { dynamic d = new D(); Console.WriteLine(d.M()); } }
