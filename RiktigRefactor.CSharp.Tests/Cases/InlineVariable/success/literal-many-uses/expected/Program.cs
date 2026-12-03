using System;

class Program
{
    static void Main()
    {
        var total = 3 * 3 + 3;
        if (total != 12)
        {
            throw new Exception("total " + total);
        }
    }
}
