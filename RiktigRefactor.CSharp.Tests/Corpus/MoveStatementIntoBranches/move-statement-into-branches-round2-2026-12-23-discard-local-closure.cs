// ATTACK a -
using System;
class P
{
    static int F() { Console.WriteLine("F"); return 7; }
    static void Run(bool c)
    {
        Action show = () => { };
        if (c)
        {
            int _ = 1;
            show = () => Console.WriteLine(_);
        }
        else
        {
            Console.WriteLine("else");
        }
        /*@a*/_ = F();
        show();
    }
    static void Main() { Run(true); Run(false); }
}
