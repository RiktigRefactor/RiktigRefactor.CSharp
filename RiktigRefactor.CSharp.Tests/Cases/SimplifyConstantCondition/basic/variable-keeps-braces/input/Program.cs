using System;

class Program
{
    static void Main()
    {
        /*|*/if (true)
        {
            var name = 1;
            Check(name, 1);
        }

        {
            var name = "two";
            Check(name, "two");
        }
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
