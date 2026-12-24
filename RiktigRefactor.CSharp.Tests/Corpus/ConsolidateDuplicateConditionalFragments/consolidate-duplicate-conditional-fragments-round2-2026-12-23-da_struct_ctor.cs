// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    struct St
    {
        public int A, B;
        public St(bool c)
        {
            /*@a*/if (c)
            {
                Console.WriteLine("x");
                A = 1;
            }
            else
            {
                B = 5;
                A = 1;
            }
            Console.WriteLine(A + B);
        }
    }
    static void Run(bool c)
    {
        var s = new St(c); Console.WriteLine(s.A + " " + s.B);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
