// ATTACK a Bar
partial class P { static int /*@a*/Foo() => 1; static void Main() { System.Console.WriteLine(Foo()); G(); } }
//// FILE Other.cs
partial class P { static void G() {
#if !DEBUG
  System.Console.WriteLine(Foo());
#endif
} }

