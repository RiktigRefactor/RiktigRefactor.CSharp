// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{

    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            try { ArgumentOutOfRangeException.ThrowIfNegative(n -
                5); } catch (Exception e) { Console.WriteLine(e.Message); }
        }
        else
        {
            n--;
            try { ArgumentOutOfRangeException.ThrowIfNegative(n -
                5); } catch (Exception e) { Console.WriteLine(e.Message); }
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
