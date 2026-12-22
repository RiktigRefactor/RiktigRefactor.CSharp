// ATTACK a Bar
class P { static int /*@a*/Foo() => 1;
#if !DEBUG
  static int Bar() => 2;
#endif
 static void Main() { System.Console.WriteLine(Foo()); } }
