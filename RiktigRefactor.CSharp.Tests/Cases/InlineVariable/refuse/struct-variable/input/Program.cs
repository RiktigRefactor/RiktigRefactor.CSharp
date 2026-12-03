using System;

struct Counter
{
    public int Value;

    public void Increment()
    {
        Value++;
    }
}

class Program
{
    static void Main()
    {
        var /*|*/counter = new Counter();
        counter.Increment();
        if (counter.Value != 1)
        {
            throw new Exception("value " + counter.Value);
        }
    }
}
