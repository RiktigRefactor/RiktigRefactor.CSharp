// ATTACK a N.Q
// ATTACK b N.Q
// ATTACK c N.Q
using System;
class P {
    public static string /*@a*/F() => @"a
  b
 cd";
    public static string /*@b*/R() => """
        x
        y
        z
        """;
    public static string /*@c*/I(int i) => $"""
        {i
   + 1}
          y{i}
        """;
    static void Main() { foreach (var c in F() + R() + I(1)) Console.Write((int)c + " "); }
}
namespace N
{
  class Q
  {
  }
}
