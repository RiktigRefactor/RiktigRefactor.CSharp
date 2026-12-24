using System;

class Program
{
    static int calls;

    static int Next() => ++calls;

    static void Main()
    {
        var total = 0;
        {
            total = Next();
        }

        if (total != 1 || calls != 1)
        {
            throw new Exception("Expected the value to be computed once.");
        }
    }
}
