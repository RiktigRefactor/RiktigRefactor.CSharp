using System;

class Program
{
    static int Twice(int value) => value * 2;

    static void Main()
    {
        var result = /*[*/Twice(4)/*]*/ + 1;
        if (result != 9)
        {
            throw new Exception("Expected 9.");
        }
    }
}
