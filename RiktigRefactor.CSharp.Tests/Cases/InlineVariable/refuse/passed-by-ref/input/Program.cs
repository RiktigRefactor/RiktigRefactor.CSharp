using System;

class Program
{
    static void Add(ref int value) => value += 2;

    static void Main()
    {
        var /*|*/count = 1;
        Add(ref count);
        if (count != 3)
        {
            throw new Exception("count " + count);
        }
    }
}
