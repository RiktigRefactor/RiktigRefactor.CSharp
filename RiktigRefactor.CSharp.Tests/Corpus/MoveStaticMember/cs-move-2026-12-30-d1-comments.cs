// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
class P { /* a */ public static int /*@a*/F() => 1; /* b */ public static int G() => 2; // both
  // about B
  /* multi
     line */ public static int /*@b*/B = 3; /* tail
  tail2 */ static int Z = 9;
  #region R
  public static int /*@c*/C() => 4; // c
  #endregion
  public static int /*@d*/D() { /* { */ return 5; } }
class M { static void Main() => Console.WriteLine(P.F() + P.G() + P.B + P.C() + P.D()); }
class Q { public static int X = 1; /* end } */ // end }
}
