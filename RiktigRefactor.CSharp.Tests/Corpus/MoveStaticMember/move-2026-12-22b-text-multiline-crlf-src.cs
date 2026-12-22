// ATTACK a N.Outer.Q
// ATTACK b N.Outer.Q
// ATTACK c N.Outer.Q
// ATTACK d N.Outer.Q
// ATTACK e N.Outer.Q
// ATTACK f R
using System;
class P
{
    public static string /*@a*/A() => @"line1
line2
    line3";
    public static string /*@b*/B() { return $@"x
  {1}
		y"; }
    public static string /*@c*/C() => """
        raw1
          raw2
        """;
    public static string /*@d*/D() =>
        "a" +
        @"b
c";
	public static string /*@e*/E()
	{
		var s = @"tab
	tabbed";
		return s;
	}
    public static string /*@f*/F() { return @"t   
   trailing  
"; }
    static void Main() { foreach (var s in new[] { A(), B(), C(), D(), E(), F() }) Console.WriteLine(s.Length + ":" + string.Join(",", System.Text.Encoding.UTF8.GetBytes(s))); }
}
//// FILE Q.cs
namespace N
{
    class Outer
    {
        class Mid { }
        public class Q
        {
            public static int Existing() => 1;
        }
    }
}
//// FILE R.cs
class R { }
