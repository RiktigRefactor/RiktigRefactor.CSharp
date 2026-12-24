// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        try
        {
            /*@a*/if (A() && o is int t) Console.WriteLine(t);
            throw new Exception("x");
        }
        catch (Exception) when ((t = 3) > 0) { Console.WriteLine("c"); }
        Console.WriteLine(P.t);
    }
}
