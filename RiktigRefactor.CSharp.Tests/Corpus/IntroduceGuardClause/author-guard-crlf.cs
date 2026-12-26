// ATTACK a -
using System;
class P
{
	static int F(bool a)
	{
		int n = 0;
		/*@a*/if (a)
		{
			n = 2;
		}
		return n;
	}
	static void Main() { Console.WriteLine(F(true) + " " + F(false)); }
}
