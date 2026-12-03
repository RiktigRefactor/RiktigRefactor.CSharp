using System;

class Program
{
    static int FirstOver(int limit)
    {
        /*|*/foreach (var number in new[] { 1, 5, 9 })
        {
            if (number > limit)
            {
                return number;
            }
        }

        return -1;
    }

    static void Main()
    {
        if (FirstOver(3) != 5)
        {
            throw new Exception($"Expected 5.");
        }
        if (FirstOver(20) != -1)
        {
            throw new Exception($"Expected -1.");
        }
    }
}
