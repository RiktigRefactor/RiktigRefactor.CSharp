using System;

class Program
{
    static int[] Start(int[] numbers)
    {
        var start = Extracted(numbers);
        start[0] = 9;
        return start;
    }

    private static int[] Extracted(int[] numbers) => numbers[..2];

    static void Main()
    {
        int[] numbers = [1, 2, 3];
        var start = Start(numbers);
        if (numbers[0] != 1 || start is not [9, 2])
        {
            throw new Exception("The range should be a new array.");
        }
    }
}
