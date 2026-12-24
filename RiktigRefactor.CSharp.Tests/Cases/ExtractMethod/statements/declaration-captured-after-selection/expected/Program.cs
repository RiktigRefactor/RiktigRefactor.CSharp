using System;

class Program
{
    static int calls;

    static int Next() => ++calls;

    static void Main()
    {
        int count = Extracted();
        Func<int> read = () => count;
        count++;
        if (read() != 4)
        {
            throw new Exception("Expected 1 + 2 + 1.");
        }
    }

    private static int Extracted()
    {
        var count = Next();
        count += Next();
        return count;
    }
}
