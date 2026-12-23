// ATTACK a -
// ATTACK b -
using System;
class P
{
    static void Main()
    {
        var count = 1;
        /*@a*/if (count > 0)
        {
            count += 1;
            Console.WriteLine(count);
        }
        else
        {
            count -= 1;
            Console.WriteLine(count);
        }
        if (count > 5) { Console.WriteLine("x"); }
        else /*@b*/if (count > 1) { count++; Console.WriteLine("y"); }
        else { count--; Console.WriteLine("y"); }
    }
}
