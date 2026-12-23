using System;

class Program
{
    static T Pick<T>(T value, bool keep)
    {
        if (keep)
        {
            return value;
        }

        /*[*/Console.Out.Flush();
        return default!;/*]*/
    }

    static void Main()
    {
        if (Pick("a", false) is not null || Pick(5, true) != 5 || Pick(5, false) != 0)
        {
            throw new Exception("The value should be the default.");
        }
    }
}
