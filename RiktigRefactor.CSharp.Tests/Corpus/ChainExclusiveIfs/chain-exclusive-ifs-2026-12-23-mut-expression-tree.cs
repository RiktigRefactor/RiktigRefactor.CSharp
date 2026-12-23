// ATTACK a -
// ATTACK b -
using System;
using System.Linq.Expressions;
class P
{
    static void M0(int v)
    {
        Expression<Func<int>> e = () => v;
        var set = Expression.Lambda<Action>(Expression.Assign(e.Body, Expression.Constant(2))).Compile();
        /*@a*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            set();
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
    }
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
        M0(1); M0(2); M1(1); M1(2);
    }
}
