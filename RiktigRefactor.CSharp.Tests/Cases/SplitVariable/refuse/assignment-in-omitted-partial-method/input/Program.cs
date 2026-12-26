using System;

partial class Program
{
    static partial void Trace(int value);

    static void Main()
    {
        var number = 1;
        /*|*/number = 2;
        Trace(number = 5);
        if (number != 2)
        {
            throw new Exception($"Expected 2 but got {number}.");
        }
    }
}
