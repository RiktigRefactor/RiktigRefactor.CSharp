// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        int a = 1;
        /*@a*/if (true)
        {
            if (a == 1)
            {
                Console.WriteLine(1);
            }
            else /*@b*/if (false)
            {
                Console.WriteLine(2);
            }
            else
            {
                Console.WriteLine(3);
            }
        }
        else if (a == 2) { Console.WriteLine(4); }
        /*@c*/if (false)
        {
        }
        else if (a == 1)
        {
            Console.WriteLine(5);
        }
        else
        {
            Console.WriteLine(6);
        }
    }
}
