// ATTACK a0 -
// ATTACK a1 -
// ATTACK a2 -
// ATTACK a3 -
// ATTACK a3w - --allow-caller-info-changes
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
        /*@a0*//*@a0w*/if (X.Yes())
        {
            if (X.Yes())
            {
                object? o = null;
                try { ArgumentNullException.ThrowIfNull(o ??
                    null); } catch (Exception e) { Console.WriteLine(e.Message); }
            }
        }
        /*@a1*//*@a1w*/if (X.Yes())
            if (X.Yes())
            {
                object? o = null;
                try { ArgumentNullException.ThrowIfNull(o ??
                    null); } catch (Exception e) { Console.WriteLine(e.Message); }
            }
		/*@a2*//*@a2w*/if (X.Yes())
		{
			if (X.Yes())
			{
				object? o = null;
				try { ArgumentNullException.ThrowIfNull(o ??
				    null); } catch (Exception e) { Console.WriteLine(e.Message); }
			}
		}
/*@a3*//*@a3w*/if (X.Yes())
{
if (X.Yes())
{
object? o = null;
try { ArgumentNullException.ThrowIfNull(o ??
    null); } catch (Exception e) { Console.WriteLine(e.Message); }
}
}
  /*@a4*//*@a4w*/if (X.Yes())
  {
    if (X.Yes())
    {
      object? o = null;
      try { ArgumentNullException.ThrowIfNull(o ??
          null); } catch (Exception e) { Console.WriteLine(e.Message); }
    }
  }
    }
}
