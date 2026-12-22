// ATTACK a Bar
class P { static void Main() { int /*@a*/foo = 1; System.Console.WriteLine(foo + Q.V); } }
//// FILE Other.cs
class Q { public static int V =
#if !DEBUG
  2 +
#endif
  1; }

