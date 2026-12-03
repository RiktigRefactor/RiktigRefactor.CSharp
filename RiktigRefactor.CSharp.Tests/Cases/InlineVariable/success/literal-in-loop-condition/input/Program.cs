using System;

class Program
{
    static void Main()
    {
        var /*|*/limit = 3;
        var count = 0;
        while (count < limit)
        {
            count++;
        }
        if (count != 3)
        {
            throw new Exception("count " + count);
        }
    }
}
