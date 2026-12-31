// ATTACK a Q
// ATTACK b Q
using System;
class P { public static int /*@a*/F() => 1; public static int /*@b*/B = 3; static void Main() => Console.WriteLine(F() + B + Q.X); }
class Q {
  #region A
  public static int X = 1;
  #endregion
  #pragma warning disable CS0649
  #nullable disable
}
