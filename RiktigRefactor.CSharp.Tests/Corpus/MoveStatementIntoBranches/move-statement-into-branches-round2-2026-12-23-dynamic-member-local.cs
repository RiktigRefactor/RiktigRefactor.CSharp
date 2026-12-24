// ATTACK a -
using System;
class P
{
    public int Total;
    void Run(bool c, dynamic d)
    {
        if (c)
        {
            int Total = 100;
            Console.WriteLine(Total);
        }
        else
        {
            Console.WriteLine("else");
        }
        /*@a*/Total += d;
        Console.WriteLine(this.Total);
    }
    static void Main() { var p = new P(); p.Run(true, 1); p.Run(false, 2); }
}
