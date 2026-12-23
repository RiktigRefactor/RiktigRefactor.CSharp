// ATTACK a -
// ATTACK b -
using System;
class P
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p, q = false;
            /*@a*/if ((p = (m & 1) != 0) && (q = (m & 2) != 0))
                Console.WriteLine("body " + m);
            Console.WriteLine(p + " " + q);
            int n = m;
            /*@b*/if (n++ > 0 && n++ > 2 && n++ > 3)
                Console.WriteLine("body2 " + n);
            Console.WriteLine(n);
        }
    }
}
