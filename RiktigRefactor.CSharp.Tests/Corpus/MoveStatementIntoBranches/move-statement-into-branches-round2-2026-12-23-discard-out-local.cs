// ATTACK a -
using System;
class P
{
    static void G(out int x) { x = 42; }
    static void Run(bool c)
    {
        Action show = () => { };
        if (c)
        {
            var _ = 1;
            show = () => Console.WriteLine(_);
        }
        else
        {
            Console.WriteLine("else");
        }
        /*@a*/G(out _);
        show();
    }
    static void Main() { Run(true); Run(false); }
}
