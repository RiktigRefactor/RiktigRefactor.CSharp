// ATTACK a -
// ATTACK b -
// ATTACK d -
using System;
class P
{
	static void T(object? o) => Console.WriteLine(o);
	static void Main() { Run(true); Run(false); }
	static void Run(bool c)
	{
		int x = 0;
		/*@a*/if (c)
		{
			x++;
			T(@"a
			b" + x);
		}
		else
		{
			x--;
			T(@"a
			b" + x);
		}
		/*@b*/if (c)
		{
			x++;
			T("""
				a
				""" + x);
		}
		else
		{
			x--;
			T("""
				a
				""" + x);
		}
		/*@d*/if (c)
		{
			x++;
			T(x +
			    1);
		}
		else
		{
            x--;
            T(x +
                1);
		}
	}
}
