// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    class Cz
    {
        public readonly int A;
        public int B { get; }
        public Cz(bool c)
        {
            /*@a*/if (c)
            {
                A = 1;
                B = 3;
            }
            else
            {
                A = 2;
                B = 3;
            }
            Console.WriteLine(A + B);
        }
    }
    static void Run(bool c)
    {
        new Cz(c);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
