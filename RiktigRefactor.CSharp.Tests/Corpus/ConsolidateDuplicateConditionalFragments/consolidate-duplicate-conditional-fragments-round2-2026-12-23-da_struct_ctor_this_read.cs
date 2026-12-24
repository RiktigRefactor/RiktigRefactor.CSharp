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
        public St(bool c, ref St other)
        {
            /*@a*/if (c)
            {
                A = 1;
                Console.WriteLine(this.B);
            }
            else
            {
                B = 5;
                Console.WriteLine(this.B);
            }
        }
    }
    static void Run(bool c)
    {
        var s = new St { A = 9, B = 9 }; s = new St(c, ref s); Console.WriteLine(s.A + " " + s.B);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
