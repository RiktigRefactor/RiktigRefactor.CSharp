// ATTACK a T
// ATTACK b T
using System;
class S { static int Bad = int.Parse("x"); public static int /*@a*/M(int q) { try { if (q == 0) return 1; return Bad; } catch (TypeInitializationException) { return -1; } } public static string /*@b*/Q() { try { return "" + Bad; } catch (TypeInitializationException e) { return e.TypeName; } } }
class T { static int Worse = int.Parse("y"); public static int Z() => 3; }
class P { static void Main() { Console.WriteLine(S.M(0)); Console.WriteLine(S.M(1)); Console.WriteLine(S.Q()); Console.WriteLine(T.Z()); } }
