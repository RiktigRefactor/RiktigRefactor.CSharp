// ATTACK a Bar
// ATTACK b Main2
// ATTACK c Baz
class C { static int /*@a*/Foo() => 1; static int /*@c*/Qux(long x) => 2; static int Baz(int x)=>3; static void /*@b*/Main() { System.Console.WriteLine(Foo()+Qux(1)); } }
