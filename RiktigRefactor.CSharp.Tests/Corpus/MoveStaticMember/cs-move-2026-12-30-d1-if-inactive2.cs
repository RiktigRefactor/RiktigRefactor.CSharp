// ATTACK a Q
using System;
class P { 
#if false
  garbage {
#endif
 public static int /*@a*/F() => 1; static void Main() => Console.WriteLine(F() + Q.X); }
class Q {
  public static int X = 1;
}
