// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
class P
{
    static void Run(bool a, int x)
    {
        int y = int.MaxValue - 1 + x;
        try
        {
            if (a)
            {
                Console.WriteLine("a");
            }
            else checked
            {
                Console.WriteLine("!a");
            }
            /*@a*/y = unchecked(y) + 1;
            Console.WriteLine(y);
        }
        catch (OverflowException) { Console.WriteLine("overflow"); }
        y = int.MaxValue - 1 + x;
        try
        {
            if (a) checked
            {
                Console.WriteLine("a");
            }
            else
            {
                Console.WriteLine("!a");
            }
            /*@b*/y = y + 1;
            Console.WriteLine(y);
        }
        catch (OverflowException) { Console.WriteLine("overflow"); }
        int n = 0;
        if (a)
        {
            Console.WriteLine("a");
        }
        else for (int i = 0; i < 2; i++)
        {
            Console.WriteLine("loop");
        }
        /*@c*/n++;
        Console.WriteLine(n);
        if (a)
        {
            Console.WriteLine("a");
        }
        else try
        {
            Console.WriteLine("try");
        }
        finally
        {
            Console.WriteLine("fin");
        }
        /*@d*/n++;
        Console.WriteLine(n);
        if (a)
        {
            Console.WriteLine("a");
        }
        else lock (typeof(P))
        {
            Console.WriteLine("lock");
        }
        /*@e*/n++;
        Console.WriteLine(n);
        if (a)
        {
            Console.WriteLine("a");
        }
        else unsafe
        {
            Console.WriteLine("unsafe");
        }
        /*@f*/n++;
        Console.WriteLine(n);
    }
    static void Main() { Run(true, 1); Run(false, 1); Run(true, 0); }
}
