// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
using System;
class P { /* lead */ public static int A = 1, /*@a*/B = 2, C = 3; // trail
  /// <summary>doc</summary>
  [ThreadStatic] public static int /*@b*/D, E; public const string /*@c*/S = "a", T = S + "b", /*@d*/U = T + "c"; public static event Action? /*@e*/V, W;
  static void Main() { Console.WriteLine(A + B * C + D + E + S + T + U); V += () => Console.WriteLine("v"); W += () => { }; } }
class Q { }
