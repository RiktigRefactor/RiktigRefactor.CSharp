using System;

struct Counter
{
    public int Count;

    public void Bump() => Count++;
}

class Program
{
    static unsafe void Main()
    {
        var counter = new Counter();
        var pointer = &counter;
        (/*[*/*pointer/*]*/).Bump();
        if (counter.Count != 1)
        {
            throw new Exception("count " + counter.Count);
        }
    }
}
