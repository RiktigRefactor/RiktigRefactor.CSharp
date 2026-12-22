// ATTACK a Bar
class P { static int /*@a*/Foo() => 1; static void Main() {
#if DEBUG
  System.Console.WriteLine(1);
#elif TRACE
  System.Console.WriteLine(Foo());
#else
  System.Console.WriteLine(2);
#endif
 System.Console.WriteLine(Foo()); } }
