// ATTACK sel Foo
using System;
class Outer { public static string Foo(long x) => "outer";
  public class C { public int M(int x) { return /*[sel*/x + 1/*]sel*/; }
     public class N : C { public string Run() => Foo(1); } } }
class P { static void Main() { var d = new Outer.C.N(); Console.WriteLine(d.M(1) + d.Run()); } }
