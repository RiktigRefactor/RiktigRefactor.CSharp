// ATTACK a -
using System;
class P
{
    static void Run(bool c)
    {
        Action show = () => { };
        int y = 0;
        if (c)
        {
            int _ = 1;
            show = () => Console.WriteLine(_);
        }
        else
        {
            Console.WriteLine("else");
        }
        /*@a*/(_, y) = (9, 8);
        show();
        Console.WriteLine(y);
    }
    static void Main() { Run(true); Run(false); }
}
