// ATTACK a -
using System;
class P
{
    static void Main() { Q.Run(true); Q.Run(false); }
}
//// FILE Other.cs
using System;
partial class Q
{
    public static void Run(bool c)
    {
        int x = 0;
        /*@a*/if (c)
        {
            x++;
            Part(x);
        }
        else
        {
            x--;
            Part(x);
        }
    }
    static partial void Part(int v);
}
//// FILE Third.cs
partial class Q
{
    static partial void Part(int v) => System.Console.WriteLine(v);
}
