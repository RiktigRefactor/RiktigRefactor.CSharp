using System;

class Program
{
    static int Calls;

    static bool Check()
    {
        Calls++;
        return true;
    }

    static void Main()
    {
        var enabled = false;
        bool result;
        result = enabled && /*[*/Check()/*]*/;
        if (result || Calls != 0)
        {
            throw new Exception("Expected Check not to run.");
        }
    }
}
