using System;

class Program
{
    static void Main()
    {
        var /*|*/count = 1;
        count++;
        if (count != 2)
        {
            throw new Exception("count " + count);
        }
    }
}
