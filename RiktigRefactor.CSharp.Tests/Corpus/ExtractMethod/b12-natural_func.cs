// ATTACK sel Extracted --allow-delegate-identity-changes
using System;
class P { static int Foo() => 1; static void Use(Delegate d) { Console.WriteLine("D " + d.GetType().Name); } static void Use(Func<int> d) { Console.WriteLine("F"); }
  static void Main() { /*[sel*/var f = Foo; var g = (int x) => x * 2; var h = object (bool b) => b ? 1 : "s";/*]sel*/ Use(f); Use(g); Use(h); } }
