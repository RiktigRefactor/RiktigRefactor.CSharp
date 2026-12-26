// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        /*@a*/if (true)
        {
            Console.WriteLine(F());
            string F() => "local";
        }
        Console.WriteLine(F());
    }
    static string F() => "member";
}
