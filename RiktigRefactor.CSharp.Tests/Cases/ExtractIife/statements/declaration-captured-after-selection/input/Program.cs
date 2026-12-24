using System;

class Program
{
    static int calls;

    static int Next() => ++calls;

    static void Main()
    {
        /*[*/var count = Next();
        count += Next();/*]*/
        Func<int> read = () => count;
        count++;
        if (read() != 4)
        {
            throw new Exception("Expected 1 + 2 + 1.");
        }
    }
}
