using System;

class Program
{
    static void Fail() => throw new InvalidOperationException();

    static void Main()
    {
        var step = 1;
        try
        {
            /*[*/step = 2;
            Fail();/*]*/
            step = 3;
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine(step);
            if (step != 2)
            {
                throw new Exception("Expected step 2 but was " + step);
            }
        }
    }
}
