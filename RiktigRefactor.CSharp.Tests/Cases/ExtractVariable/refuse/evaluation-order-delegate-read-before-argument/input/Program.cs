using System;

class Program
{
    static Func<int, int> Operation = value => value + 1;

    static int Replace()
    {
        Operation = value => value + 100;
        return 1;
    }

    static void Main()
    {
        int result;
        result = Operation(/*[*/Replace()/*]*/);
        if (result != 2)
        {
            throw new Exception($"Expected 2 but got {result}.");
        }
    }
}
