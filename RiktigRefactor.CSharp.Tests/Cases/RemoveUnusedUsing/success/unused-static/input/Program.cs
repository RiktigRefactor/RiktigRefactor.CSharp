using System;
/*|*/using static System.Math;

class Program
{
    static void Main()
    {
        if ((Console.Out is null ? 1 : 2) != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
