// ATTACK a Q
// ATTACK b Q
using System;
class P { public static int /*@a*/F() => 1; public static int /*@b*/B = 3; static void Main() => Console.WriteLine(F() + B + Q.X); }
class Q {
  public static int X = 1;
#if false
  garbage {
#endif
}
