using System;

class Program
{
    static int Calls;

    static int Compute()
    {
        Calls++;
        return 1;
    }

    static void Main()
    {
        string? text = null;
        int? length;
        length = text?.IndexOf('a', /*[*/Compute()/*]*/);
        if (length is not null || Calls != 0)
        {
            throw new Exception("Expected Compute not to run.");
        }
    }
}
