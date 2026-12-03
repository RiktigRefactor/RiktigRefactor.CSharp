using System;

class Program
{
    static int Calls;

    static int Count()
    {
        Calls++;
        return 5;
    }

    static void Main()
    {
        var reached = false;
        var count = Count();
        if (count > 3)
        {
            reached = true;
        }

        if (!reached || Calls != 1)
        {
            throw new Exception($"Expected one call and a true condition, but got {Calls} calls and reached = {reached}.");
        }
    }
}
