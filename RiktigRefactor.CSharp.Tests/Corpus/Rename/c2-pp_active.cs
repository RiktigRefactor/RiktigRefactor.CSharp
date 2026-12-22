// ATTACK a Bar
class P { static int /*@a*/Foo() => 1; static void Main() {
#if DEBUG
  System.Console.WriteLine(Foo());
#else
  System.Console.WriteLine(Foo() + 1);
#endif
 } }
