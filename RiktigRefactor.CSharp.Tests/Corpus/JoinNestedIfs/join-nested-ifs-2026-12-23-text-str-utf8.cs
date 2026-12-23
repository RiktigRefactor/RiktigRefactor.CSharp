// ATTACK a0 -
// ATTACK a1 -
// ATTACK a2 -
// ATTACK a3 -
// ATTACK a4 -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class X
{
    public static bool Yes() => Environment.TickCount64 != -5;
    public static T Show<T>(T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("<" + e + ">=" + v); return v; }
    public static T Ext<T>(this T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("ext<" + e + ">"); return v; }
    public static void P(string s) { Console.WriteLine("[" + s.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t") + "]"); }
}
class P
{
    static int a = 1, b = 2;
    static void Main()
    {
        /*@a0*/if (X.Yes())
        {
            if (X.Yes())
            {
                X.P(System.Text.Encoding.UTF8.GetString(@"l1
                    l2"u8) + System.Text.Encoding.UTF8.GetString("""
                    r1
                      r2
                    """u8));
            }
        }
        /*@a1*/if (X.Yes())
            if (X.Yes())
            {
                X.P(System.Text.Encoding.UTF8.GetString(@"l1
                    l2"u8) + System.Text.Encoding.UTF8.GetString("""
                    r1
                      r2
                    """u8));
            }
		/*@a2*/if (X.Yes())
		{
			if (X.Yes())
			{
				X.P(System.Text.Encoding.UTF8.GetString(@"l1
				    l2"u8) + System.Text.Encoding.UTF8.GetString("""
				    r1
				      r2
				    """u8));
			}
		}
/*@a3*/if (X.Yes())
{
if (X.Yes())
{
X.P(System.Text.Encoding.UTF8.GetString(@"l1
    l2"u8) + System.Text.Encoding.UTF8.GetString("""
    r1
      r2
    """u8));
}
}
  /*@a4*/if (X.Yes())
  {
    if (X.Yes())
    {
      X.P(System.Text.Encoding.UTF8.GetString(@"l1
          l2"u8) + System.Text.Encoding.UTF8.GetString("""
          r1
            r2
          """u8));
    }
  }
    }
}
