// ATTACK a Bar
class C { public string /*@a*/Foo() => "foo"; }
class P { static void Main() { dynamic d = new C(); System.Console.WriteLine(d.F‌oo()); System.Console.WriteLine(d.F\u200Coo()); } }
