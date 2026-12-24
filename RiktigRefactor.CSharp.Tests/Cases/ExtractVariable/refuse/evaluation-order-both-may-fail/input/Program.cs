using System;

class Program
{
    static int Add(int first, int second) => first + second;

    static void Main()
    {
        string text = null;
        var zero = 0;
        try
        {
            Add(text.Length, /*[*/1 / zero/*]*/);
        }
        catch (NullReferenceException)
        {
            return;
        }

        throw new Exception("The first argument fails first.");
    }
}
