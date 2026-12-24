// ATTACK a -
// ATTACK b -
// ATTACK d -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{

    static void Run(bool c)
    {
        foreach (var k in new[] { 1, 2, 3 })
        {
            switch (k)
            {
                case 1:
                    /*@a*/if (c)
                    {
                        Console.WriteLine("a");
                        goto case 2;
                    }
                    else
                    {
                        Console.WriteLine("b");
                        goto case 2;
                    }
                case 2:
                    /*@b*/if (c)
                    {
                        Console.WriteLine("c");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("d");
                        break;
                    }
                default:
                    /*@d*/if (c)
                    {
                        Console.WriteLine("e");
                        Console.WriteLine("S");
                    }
                    else
                    {
                        Console.WriteLine("f");
                        Console.WriteLine("S");
                    }
                    break;
            }
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
