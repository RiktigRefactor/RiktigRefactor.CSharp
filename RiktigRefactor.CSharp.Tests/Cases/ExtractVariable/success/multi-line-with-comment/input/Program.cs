using System;

class Program
{
    static int Add(int first, int second) => first + second;

    static void Main()
    {
        if (true)
        {
            int message;
            message = Math.Max(
                0,
                /*[*/Add(1, /* the second */
                    2)/*]*/);
            if (message != 3)
            {
                throw new Exception("Expected 3.");
            }
        }
    }
}
