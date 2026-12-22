// ATTACK a Bar
class P { static int /*@a*/Foo() => 1; static void Main() { System.Console.WriteLine(Foo());
#if !DEBUG
#if true
  System.Console.WriteLine($"a{ Foo() }b");
#endif
#endif
 } }
