using System;

class Program
{
    static void Main()
    {
        Check(new Counter(1).Next(), 4);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

class Counter(int count)
{
    public int Next()
    {
        /*|*/count = 2;
        return count + Read();
    }

    int Read() => count;
}
