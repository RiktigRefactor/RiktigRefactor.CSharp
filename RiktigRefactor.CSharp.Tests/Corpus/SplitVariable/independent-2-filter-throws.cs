// ATTACK a second
using System;
class P
{
    static void Throw() => throw new ArgumentException("x");
    static bool Boom(int v) => throw new Exception("in filter");
    static void Main()
    {
        int x = 0;
        Console.WriteLine(x);
        /*@a*/x = 1;
        try { Throw(); }
        catch (ArgumentException) when (Boom(x = 7)) { Console.WriteLine("no"); }
        catch (Exception) { Console.WriteLine(x); }
    }
}
