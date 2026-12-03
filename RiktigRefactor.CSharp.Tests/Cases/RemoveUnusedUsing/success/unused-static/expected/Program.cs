using System;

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
