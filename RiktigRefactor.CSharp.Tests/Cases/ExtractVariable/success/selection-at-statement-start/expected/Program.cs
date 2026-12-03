using System;

class Program
{
    static int Calls;

    static int Create()
    {
        Calls++;
        return 7;
    }

    static void Main()
    {
        var created = Create();
        created.ToString();
        if (Calls != 1)
        {
            throw new Exception("Expected one call.");
        }
    }
}
