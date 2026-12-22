// ATTACK sel Foo
using System;
class Outer { public static string Foo(long x) => "outer";
  public class C { public int M(int x) { return /*[sel*/x + 1/*]sel*/; }
     public class N { public string Run() => F\u006fo(1); } } }
class P { static void Main() { var d = new Outer.C.N(); Console.WriteLine(new Outer.C().M(1) + d.Run()); } }
