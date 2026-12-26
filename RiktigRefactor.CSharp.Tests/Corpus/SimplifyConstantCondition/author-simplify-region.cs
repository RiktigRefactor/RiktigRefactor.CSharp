// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        #region r
        /*@a*/if (false)
        {
            Console.WriteLine(1);
        }
        #endregion
        Console.WriteLine(3);
    }
}
