// ATTACK a Bar
class P { static int /*@a*/Foo() => 1; static void Main() {
#if !DEBUG
  System.Console.WriteLine(Foo());
#endif
  System.Console.WriteLine(Foo()); } }
