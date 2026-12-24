// ATTACK a -
using System;
class P
{
    static void Run(bool c)
    {
        int count = 3;
        if (c)
        {
            Func<object, string> nameof = o => "hijack";
            Console.WriteLine(nameof(1));
        }
        else
        {
            Console.WriteLine("else");
        }
        /*@a*/Console.WriteLine(nameof(count));
    }
    static void Main() { Run(true); Run(false); }
}
