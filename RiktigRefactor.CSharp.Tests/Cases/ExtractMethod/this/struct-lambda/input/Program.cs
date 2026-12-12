using System;

struct Meter
{
    public int Twice(int value)
    {
        Func<int, int> twice = number => /*[*/number * 2/*]*/;
        return twice(value);
    }
}

class Program
{
    static void Main()
    {
        if (new Meter().Twice(4) != 8)
        {
            throw new Exception("The result should be 8.");
        }
    }
}
