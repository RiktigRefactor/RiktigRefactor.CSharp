// ATTACK a Bar
// ATTACK b Foo
// ATTACK c flag
class C { public string /*@a*/Foo() => "foo"; public string /*@b*/Baz() => "baz"; public string Q(int /*@c*/x) => "q" + x; }
class P { static void Main() { dynamic d = new C(); System.Console.WriteLine(d.Foo()); try { System.Console.WriteLine(d.Bar()); } catch (System.Exception e) { System.Console.WriteLine(e.GetType().Name); } System.Console.WriteLine(new C().Baz()); try { System.Console.WriteLine(d.Q(flag: 1)); } catch (System.Exception e) { System.Console.WriteLine(e.GetType().Name); } } }
