using System;

class Program
{
    static void Main()
    {
        Func<int, int, int> scale = (value, factor) => /*[*/value * factor + 1/*]*/;
        if (scale(4, 5) != 21)
        {
            throw new Exception("The result should be 21.");
        }
    }
}
