// ATTACK a Bar
class P { static int /*@a*/Foo() => 1; static void Main() { System.Console.WriteLine(Foo());
#if !DEBUG
  System.Console.WriteLine($@"{Foo() + 1}");
#endif
 } }
