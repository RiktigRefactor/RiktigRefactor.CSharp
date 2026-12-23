using System;

class Program
{
    static int NextMultiple(int number, int factor)
    {
        return ((Func<int, int, int>)(static (number, factor) =>
        {
            while (true)
            {
                if (number % factor == 0)
                {
                    return number;
                }

                number++;
            }
        }))(number, factor);
    }

    static void Main()
    {
        if (NextMultiple(10, 7) != 14)
        {
            throw new Exception("The next multiple of 7 is 14.");
        }
    }
}
