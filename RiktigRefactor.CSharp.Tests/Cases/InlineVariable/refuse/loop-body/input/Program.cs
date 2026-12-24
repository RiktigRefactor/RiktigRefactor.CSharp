using System;

class Program
{
    static int calls;

    static int Next() => ++calls;

    static void Main()
    {
        var sum = 0;
        var /*|*/n = Next();
        foreach (var each in new[] { 1, 2, 3 })
        {
            sum += n;
        }

        if (calls != 1 || sum != 3)
        {
            throw new Exception("calls " + calls);
        }
    }
}
