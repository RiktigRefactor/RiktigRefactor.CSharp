using System;

class Program
{
    static int Twice(int value) => value * 2;

    static void Main()
    {
        var twice = Twice(4);
        var result = twice + 1;
        if (result != 9)
        {
            throw new Exception("Expected 9.");
        }
    }
}
