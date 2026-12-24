// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Run(bool c)
    {
        int n = 0;
        
        Func<int> g = () => {
        /*@a*/if (c)
        {
            n++;
            return F(n) + 1;
        }
        else
        {
            n--;
            return F(n) + 1;
        }
        return 0; }; Console.WriteLine(g());
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
