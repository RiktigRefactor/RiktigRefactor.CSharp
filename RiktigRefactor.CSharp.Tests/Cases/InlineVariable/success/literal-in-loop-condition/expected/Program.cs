using System;

class Program
{
    static void Main()
    {
        var count = 0;
        while (count < 3)
        {
            count++;
        }
        if (count != 3)
        {
            throw new Exception("count " + count);
        }
    }
}
