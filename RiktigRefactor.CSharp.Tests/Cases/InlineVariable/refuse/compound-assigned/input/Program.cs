using System;

class Program
{
    static void Main()
    {
        var /*|*/total = 1;
        total += 4;
        if (total != 5)
        {
            throw new Exception("total " + total);
        }
    }
}
