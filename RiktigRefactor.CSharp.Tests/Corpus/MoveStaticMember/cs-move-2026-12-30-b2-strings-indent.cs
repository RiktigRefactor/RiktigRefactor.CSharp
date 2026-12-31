// ATTACK a N.O.Q
// ATTACK b N.O.Q
// ATTACK c N.O.Q
// ATTACK d N.O.Q
// ATTACK e N.O.Q
using System;
class P
{
    public static string /*@a*/F() => @"x
    y
  z";
    public static string /*@b*/G(int i) => $@"x
    {i
      + 1} y
  z";
    public static string /*@c*/H() => """
      a
        b
      """;
    public static string /*@d*/J(int i) => $$"""
	a {{
i}}
	  b
	""";
    public const string /*@e*/K = @"
      k
";
    static void Main() { Console.WriteLine((F() + G(1) + H() + J(1) + K).Replace(" ", ".").Replace("\t", "T")); }
}
namespace N
{
  class O {
		public class Q
		{
		}
  }
}
