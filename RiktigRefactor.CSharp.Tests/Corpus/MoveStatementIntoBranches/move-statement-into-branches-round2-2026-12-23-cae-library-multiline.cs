// ATTACK a -
using System;
class P
{
    static void Run(int a, int b)
    {
        try
        {
            if (a > 0)
            {
                Console.WriteLine("pos");
            }
            else
            {
                Console.WriteLine("neg");
            }
            /*@a*/ArgumentOutOfRangeException.ThrowIfNegative(a +
                b);
        }
        catch (ArgumentOutOfRangeException e)
        {
            Console.WriteLine(e.ParamName);
        }
    }
    static void Main() { Run(1, -5); Run(-1, -5); }
}
