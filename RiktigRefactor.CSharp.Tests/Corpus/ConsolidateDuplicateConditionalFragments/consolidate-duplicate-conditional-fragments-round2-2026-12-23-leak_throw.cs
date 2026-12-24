// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int k = 7;
    static void Run(bool c)
    {
        object o = 5;
        int n = 0;
        try
        {
            /*@a*/if (c)
            {
                n++;
                throw new Exception((o is int k ? k : 0).ToString());
            }
            else
            {
                n--;
                throw new Exception((o is int k ? k : 0).ToString());
            }
        }
        catch (Exception e) { Console.WriteLine(e.Message + k + n); }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
