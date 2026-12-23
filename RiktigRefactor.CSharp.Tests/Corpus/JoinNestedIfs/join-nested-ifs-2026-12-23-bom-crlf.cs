// ATTACK a -
using System;
class P
{
	static bool Y() => Environment.TickCount64 != -5;
	static void Main()
	{
		/*@a*/if (Y())
		{
			if (Y())
			{
				Console.WriteLine(@"a
				b".Length);
			}
		}
	}
}
