using System;

class Program
{
    static int Add(int first, int second) => first + second;

    static void Main()
    {
        if (true)
        {
            int message;
            var description = Add(1, /* the second */
                    2);
            message = Math.Max(
                0,
                description);
            if (message != 3)
            {
                throw new Exception("Expected 3.");
            }
        }
    }
}
