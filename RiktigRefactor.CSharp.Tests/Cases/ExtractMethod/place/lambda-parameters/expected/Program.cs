using System;

class Program
{
    static void Main()
    {
        Func<int, int, int> scale = (value, factor) => Extracted(value, factor);
        if (scale(4, 5) != 21)
        {
            throw new Exception("The result should be 21.");
        }
    }

    private static int Extracted(int value, int factor) => value * factor + 1;
}
