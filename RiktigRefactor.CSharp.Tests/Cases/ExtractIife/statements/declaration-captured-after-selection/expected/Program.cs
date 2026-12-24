using System;

class Program
{
    static int calls;

    static int Next() => ++calls;

    static void Main()
    {
        int count = ((Func<int>)(static () =>
        {
            var count = Next();
            count += Next();
            return count;
        }))();
        Func<int> read = () => count;
        count++;
        if (read() != 4)
        {
            throw new Exception("Expected 1 + 2 + 1.");
        }
    }
}
