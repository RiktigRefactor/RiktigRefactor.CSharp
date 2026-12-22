// ATTACK a Bar
// ATTACK b Q‌ux
class P { static int /*@a*/Foo() => 1; static int /*@b*/Zed() => 2;
 static void Main() { System.Console.WriteLine(Foo() + Zed()); G(); } static void G() {
#if !DEBUG
  System.Console.WriteLine(F\u006fo());
  int Qux = 1;
  System.Console.WriteLine(Zed() + Qux);
#endif
 } }
