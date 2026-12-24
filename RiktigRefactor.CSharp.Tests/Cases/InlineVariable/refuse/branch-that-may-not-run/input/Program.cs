using System;

class Program
{
    static int calls;

    static int Next() => ++calls;

    static int Choose(bool flag)
    {
        var /*|*/n = Next();
        if (flag)
        {
            return n;
        }

        return 0;
    }

    static void Main()
    {
        Choose(false);
        if (calls != 1)
        {
            throw new Exception("calls " + calls);
        }
    }
}
