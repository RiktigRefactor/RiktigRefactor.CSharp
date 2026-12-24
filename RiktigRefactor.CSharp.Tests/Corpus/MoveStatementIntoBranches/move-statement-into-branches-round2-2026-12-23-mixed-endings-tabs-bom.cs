// ATTACK a -
// ATTACK b -
using System;
class P
{
	static void T(string s) => Console.WriteLine(s.Replace("\r", "CR").Replace("\n", "LF").Replace("\t", "TAB"));
	static void Run(bool c)
	{
		if (c)
		{
			T("1t");
		}
		else
		{
			T("1e");
		}
				/*@a*/T(@"x
		y
		z");
        if (c)
        {
			T("2t");
        }
        else
        {
  	  T("2e");
        }
	/*@b*/T("""
		q
			r
		""");
	}
	static void Main() { Run(true); Run(false); }
}