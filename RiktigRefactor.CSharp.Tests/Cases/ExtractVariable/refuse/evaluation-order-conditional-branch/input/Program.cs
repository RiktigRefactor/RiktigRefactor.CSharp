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
        var flag = false;
        int result;
        result = flag ? /*[*/Compute()/*]*/ : 0;
        if (result != 0 || Calls != 0)
        {
            throw new Exception("Expected Compute not to run.");
        }
    }
}
