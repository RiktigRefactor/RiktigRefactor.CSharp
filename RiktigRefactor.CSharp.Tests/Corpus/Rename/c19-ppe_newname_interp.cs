// ATTACK a Bar
class P { static int /*@a*/Foo() => 1; static void Main() { System.Console.WriteLine(Foo());
#if !DEBUG
  System.Func<int> Bar = () => 7;
  System.Console.WriteLine($"{Bar()}");
#endif
 } }
