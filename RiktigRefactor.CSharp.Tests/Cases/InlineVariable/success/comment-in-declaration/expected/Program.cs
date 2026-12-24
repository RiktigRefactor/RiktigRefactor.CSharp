using System;

class Program
{
    static void Main()
    {
        var total = 3 * 2;
        if (total != 6)
        {
            throw new Exception("total " + total);
        }
    }
}
