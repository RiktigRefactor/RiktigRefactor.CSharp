using System;

class Program
{
    static void Main()
    {
        var numbers = new[] { 1, 2 };
        (/*[*/numbers[0]/*]*/, _) = (5, 6);
        if (numbers[0] != 5)
        {
            throw new Exception("Expected the element to be assigned.");
        }
    }
}
