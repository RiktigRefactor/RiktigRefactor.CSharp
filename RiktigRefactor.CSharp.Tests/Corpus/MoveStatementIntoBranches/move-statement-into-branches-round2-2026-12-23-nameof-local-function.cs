// ATTACK a -
using System;
class P
{
    static void Run(bool c)
    {
        int count = 3;
        if (c)
        {
            Console.WriteLine(nameof("x"));
            string nameof(object o) => "hijack";
        }
        else
        {
            Console.WriteLine("else");
        }
        /*@a*/Console.WriteLine(nameof(count));
    }
    static void Main() { Run(true); Run(false); }
}
