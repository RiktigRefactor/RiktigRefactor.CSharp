using System;

class Program
{
    static void Main()
    {
        var numbers = new[] { 1, 2, 3 };
        var /*|*/index = 1;
        numbers[index] = 5;
        if (numbers[1] != 5)
        {
            throw new Exception("number " + numbers[1]);
        }
    }
}
