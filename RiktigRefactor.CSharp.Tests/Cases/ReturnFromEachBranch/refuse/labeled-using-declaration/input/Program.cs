using System;

class Program
{
    class Guard : IDisposable
    {
        public void Dispose()
        {
        }
    }

    static int Pick(bool flag)
    {
        L: using var guard = new Guard();
        int result;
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
        if (Pick(true) != 1 || Pick(false) != 2)
        {
            throw new Exception("Expected 1 and 2.");
        }
    }
}
