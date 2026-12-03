using System;

class Program
{
    static Func<int> Reader;

    static int Pick(bool flag)
    {
        var result = 0;
        int Read() => result;
        Reader = Read;
        if (flag)
        {
            result = 1;
        }
        else
        {
            result = 2;
        }
        return /*|*/result;
    }

    static void Main()
    {
        Pick(true);
        if (Reader() != 1)
        {
            throw new Exception($"Expected the captured variable to hold 1 but it holds {Reader()}.");
        }
    }
}
