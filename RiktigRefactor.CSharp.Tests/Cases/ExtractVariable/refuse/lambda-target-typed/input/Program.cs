using System;

class Program
{
    static void Main()
    {
        Func<int, int> increment = /*[*/value => value + 1/*]*/;
        if (increment(1) != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
