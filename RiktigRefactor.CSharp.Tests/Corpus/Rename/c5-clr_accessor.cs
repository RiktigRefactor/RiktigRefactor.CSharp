// ATTACK a Foo
// ATTACK b get_Bar
// ATTACK c get_Item
interface I { int get_Foo() { return -1; } int Bar => -2; int this[int i] => -3; }
class D : I { public virtual int /*@a*/Prop => 1; public virtual int /*@b*/Meth() => 2; public virtual int /*@c*/At(int i) => 3; }
class P { static void Main() { I i = new D(); System.Console.WriteLine(i.get_Foo() + " " + i.Bar + " " + i[0]); var d = new D(); System.Console.WriteLine(d.Prop + d.Meth() + d.At(0)); } }
