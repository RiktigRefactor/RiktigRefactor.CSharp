// ATTACK a N.M.Q
using System;
class P {
	public static string /*@a*/F() => """
		x

		  y  
		   
		""".Replace("\t", "T");
    static void Main() { Console.WriteLine(F().Replace(" ", ".")); }
}
namespace N.M
{
    class Q
    {
        public static int Z;
    }
}
