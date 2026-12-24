using System;

class Program
{
    static int calls;

    static int[] Numbers()
    {
        calls++;
        return [1, 2, 3];
    }

    static void Main()
    {
        var total = 0;
        var /*|*/numbers = Numbers();
        foreach (var number in numbers)
        {
            total += number;
        }

        if (total != 6 || calls != 1)
        {
            throw new Exception("Expected the numbers to be read once.");
        }
    }
}
