using System;
/*|*/using Money = System.Decimal;

class Program
{
    static void Main()
    {
        Money price = 2m;
        if (price != 2m)
        {
            throw new Exception("Expected 2m.");
        }
    }
}
