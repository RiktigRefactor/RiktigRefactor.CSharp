// ATTACK a F‌oo
// ATTACK b F\u006fo
class C { public string /*@a*/Baz() => "baz"; public string /*@b*/Qux() => "qux"; }
class P { static void Main() { dynamic d = new C(); try { System.Console.WriteLine(d.Foo()); } catch (System.Exception e) { System.Console.WriteLine(e.GetType().Name); } System.Console.WriteLine(new C().Baz() + new C().Qux()); } }
