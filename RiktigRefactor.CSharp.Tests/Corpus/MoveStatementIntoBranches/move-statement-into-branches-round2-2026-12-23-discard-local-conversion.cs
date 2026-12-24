// ATTACK a -
using System;
struct Loud
{
    public static implicit operator Loud(int i) { Console.WriteLine("conv " + i); return default; }
}
class P
{
    static void Run(bool c)
    {
        if (c)
        {
            Loud _ = default;
            Console.WriteLine("then");
        }
        else
        {
            Console.WriteLine("else");
        }
        /*@a*/_ = 5;
    }
    static void Main() { Run(true); Run(false); }
}
