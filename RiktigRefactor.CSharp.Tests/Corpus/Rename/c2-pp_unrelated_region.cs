// ATTACK a Bar
class P { static int /*@a*/Foo() => 1; static void Main() {
#if DEBUG
  System.Console.WriteLine("dbg");
#else
  System.Console.WriteLine("rel");
#endif
  System.Console.WriteLine(Foo()); } }
