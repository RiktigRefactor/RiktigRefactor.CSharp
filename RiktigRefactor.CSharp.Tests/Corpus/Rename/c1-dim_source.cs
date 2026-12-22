// ATTACK a Foo
// ATTACK b Foo
interface I { void Foo() => System.Console.WriteLine("I.Foo"); }
class B { public void /*@b*/Baz() => System.Console.WriteLine("B.Baz"); }
class C : I { public void /*@a*/Bar() => System.Console.WriteLine("C.Bar"); }
class D : B, I { }
class P { static void Main() { I i = new C(); i.Foo(); new C().Bar(); I j = new D(); j.Foo(); new D().Baz(); } }
