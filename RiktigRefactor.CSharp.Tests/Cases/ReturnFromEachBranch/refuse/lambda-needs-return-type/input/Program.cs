using System;

class Program
{
    static object Pick(bool flag)
    {
        Func<int> result = null;
        if (flag)
        {
            result = () => 1;
        }
        else
        {
            result = () => 2;
        }
        return /*|*/result;
    }

    static void Main()
    {
        var picked = (Func<int>)Pick(false);
        if (picked() != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
