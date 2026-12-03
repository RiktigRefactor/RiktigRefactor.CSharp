using System;
/*|*/using static System.Math;

class Program
{
    static void Main()
    {
        if (Max(1, 2) != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
