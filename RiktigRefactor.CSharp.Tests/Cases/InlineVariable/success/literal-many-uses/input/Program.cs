using System;

class Program
{
    static void Main()
    {
        var /*|*/rate = 3;
        var total = rate * rate + rate;
        if (total != 12)
        {
            throw new Exception("total " + total);
        }
    }
}
