// ATTACK a -
using System;
partial class P
{
    static void Main()
    {
        for (int k = 0; k < 3; k++) Run(k);
    }
}
//// FILE Other.cs
using System;
partial class P
{
    static int total;
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Console.WriteLine("t");
        }
        else
        {
            Console.WriteLine("e");
        }
        /*@a*/Console.WriteLine("s" + k + total);
    }
}
//// FILE Third.cs
using System;
partial class P
{
    static void Run2(int k)
    {
        if (k % 2 == 0)
        {
            Console.WriteLine("t");
        }
        else
        {
            Console.WriteLine("e");
        }
        Console.WriteLine("s" + k + total);
    }
}
