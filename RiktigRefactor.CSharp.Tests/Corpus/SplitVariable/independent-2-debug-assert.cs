// ATTACK a second
using System;
using System.Diagnostics;
class P
{
    static void Main()
    {
        int x = 0;
        Console.WriteLine(x);
        /*@a*/x = 1;
        Debug.Assert((x = 5) == 5);
        Console.WriteLine(x);
    }
}
