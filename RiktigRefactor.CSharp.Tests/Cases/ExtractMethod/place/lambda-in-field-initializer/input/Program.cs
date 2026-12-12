using System;

class Program
{
    static readonly Func<int, int> Twice = value => /*[*/value * 2/*]*/;

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new Exception("The result should be 8.");
        }
    }
}
