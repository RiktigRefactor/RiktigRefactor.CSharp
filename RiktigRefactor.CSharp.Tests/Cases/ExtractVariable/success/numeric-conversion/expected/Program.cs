using System;

class Program
{
    static int Half() => 2;

    static void Main()
    {
        var half = Half();
        long total = half;
        if (total != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
