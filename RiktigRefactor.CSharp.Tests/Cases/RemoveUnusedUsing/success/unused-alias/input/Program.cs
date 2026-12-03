using System;
/*|*/using Money = System.Decimal;

class Program
{
    static void Main()
    {
        if (Math.Max(1, 2) != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
