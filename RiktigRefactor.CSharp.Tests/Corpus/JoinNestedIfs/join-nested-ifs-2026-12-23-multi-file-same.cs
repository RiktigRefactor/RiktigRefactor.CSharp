// ATTACK a -
// ATTACK b -
using System;
partial class P
{
    static bool Y(int k) { Console.Write(k + " "); return Environment.TickCount64 != -5; }
    static void Main()
    {
        /*@a*/if (Y(1))
        {
            if (Y(2))
            {
                Console.WriteLine("main");
            }
        }
        Other();
    }
}
//// FILE Other.cs
using System;
partial class P
{
    static void Other()
    {
        /*@b*/if (Y(1))
        {
            if (Y(2))
            {
                Console.WriteLine("main");
            }
        }
    }
}
//// FILE Sub/Other.cs
using System;
partial class P
{
    static void Third()
    {
        if (Y(1))
        {
            if (Y(2))
            {
                Console.WriteLine("main");
            }
        }
    }
}
