using System;

class Program
{
    static Action change = () => { };

    static int Read(int number)
    {
        change();
        return number;
    }

    static int Run()
    {
        var number = 1;
        change = () => number = 5;
        var read = /*|*/Read(number);
        return read;
    }

    static void Main()
    {
        Check(Run(), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
