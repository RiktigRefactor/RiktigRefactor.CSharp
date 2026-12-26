// ATTACK a second
using System;
class P
{
    static void Throw() => throw new ArgumentException("x");
    static void Main()
    {
        int x = 0;
        Console.WriteLine(x);
        /*@a*/x = 1;
        try { Throw(); }
        catch (InvalidOperationException) when ((x = 5) > 100) { Console.WriteLine("no"); }
        catch (ArgumentException) when ((x = 7) > 100) { Console.WriteLine("no"); }
        catch (Exception) { Console.WriteLine(x); }
    }
}
