using System;

class Program
{
    static void Main()
    {
        static int Twice(int value) => value * 2;

        /*[*/Func<int, int> twice = Twice;/*]*/
        if (twice(4) != 8)
        {
            throw new Exception("The result should be 8.");
        }
    }
}
