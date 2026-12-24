using System;

class Program
{
    static void Main()
    {
        var /*|*/rate = 3; // the rate
        var total = rate * 2;
        if (total != 6)
        {
            throw new Exception("total " + total);
        }
    }
}
