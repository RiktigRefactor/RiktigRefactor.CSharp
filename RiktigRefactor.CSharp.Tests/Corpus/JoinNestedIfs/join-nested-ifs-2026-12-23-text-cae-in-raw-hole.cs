// ATTACK a0 -
// ATTACK a0w - --allow-caller-info-changes
// ATTACK a1 -
// ATTACK a1w - --allow-caller-info-changes
// ATTACK a2 -
// ATTACK a2w - --allow-caller-info-changes
// ATTACK a3 -
// ATTACK a3w - --allow-caller-info-changes
// ATTACK a4 -
// ATTACK a4w - --allow-caller-info-changes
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
        /*@a0*//*@a0w*/if (X.Yes())
        {
            if (X.Yes())
            {
                Console.WriteLine($"""
                    v{X.Show(a +
                        b)}w
                    """);
            }
        }
        /*@a1*//*@a1w*/if (X.Yes())
            if (X.Yes())
            {
                Console.WriteLine($"""
                    v{X.Show(a +
                        b)}w
                    """);
            }
		/*@a2*//*@a2w*/if (X.Yes())
		{
			if (X.Yes())
			{
				Console.WriteLine($"""
				    v{X.Show(a +
				        b)}w
				    """);
			}
		}
/*@a3*//*@a3w*/if (X.Yes())
{
if (X.Yes())
{
Console.WriteLine($"""
    v{X.Show(a +
        b)}w
    """);
}
}
  /*@a4*//*@a4w*/if (X.Yes())
  {
    if (X.Yes())
    {
      Console.WriteLine($"""
          v{X.Show(a +
              b)}w
          """);
    }
  }
    }
}
