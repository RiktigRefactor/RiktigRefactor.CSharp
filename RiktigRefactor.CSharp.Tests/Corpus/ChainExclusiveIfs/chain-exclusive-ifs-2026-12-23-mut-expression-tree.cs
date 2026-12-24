// ATTACK b -
using System;
using System.Linq.Expressions;
class P
{
    static void M1(int v)
    {
        Expression<Func<bool>> e = () => v == 1;
        /*@b*/if (v == 1)
        {
            Console.WriteLine("M1 first " + e.Compile()());
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void Main()
    {
        M1(1); M1(2);
    }
}
