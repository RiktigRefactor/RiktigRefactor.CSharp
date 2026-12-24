using System;

class Program
{
    static void Main()
    {
        var price = 20;
        var /*|*/doubled = price * 2;
        var total = doubled + 2;
#if NEVER_DEFINED
        Console.Write(doubled);
#endif
        if (total != 42)
        {
            throw new Exception("Expected 42.");
        }
    }
}
