// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
using System.Runtime.CompilerServices;
class P
{
    static void Show(int v, [CallerArgumentExpression("v")] string? e = null) => Console.WriteLine(e + "=" + v);
    static void Main()
    {
        int r = 0;
        /*@a*/if (true) { r++; } r += 10; // tail
        /*@b*/if (true) { r++; // c
        } r += 100;
        /*@c*/if (false) r += 1000; else /* k */ { r += 2000; } // t
		/*@d*/if (true)
		{
			Show(r +
				1);
		}
        /*@e*/if (true) { Show(r+1); }
        if (r > 0) { r++; } else /*@f*/if (true) { r--; } // gone
        else { r = -5; }
        /*@g*/if (true) { ; }
        Console.WriteLine(r);
    }
}
