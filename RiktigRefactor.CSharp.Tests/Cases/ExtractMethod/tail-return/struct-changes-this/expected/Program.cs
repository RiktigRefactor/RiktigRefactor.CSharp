using System;

struct Counter
{
    int count;

    public int Next()
    {
        return Extracted();
    }

    private int Extracted()
    {
        if (count == 2)
        {
            return count;
        }

        count++;
        return count;
    }
}

class Program
{
    static void Main()
    {
        var counter = new Counter();
        if (counter.Next() != 1 || counter.Next() != 2 || counter.Next() != 2)
        {
            throw new Exception("The counter should stop at 2.");
        }
    }
}
