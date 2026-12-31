// ATTACK a N.Q
// ATTACK b N.Q
using System;
class P {
    public static string /*@a*/F() => @"a   b c 	d";
    public static string /*@b*/R() => """
        x         y
        z
        """;
    static void Main() { foreach (var c in F() + R()) Console.Write((int)c + " "); }
}
namespace N
{
  class Q
  {
  }
}
