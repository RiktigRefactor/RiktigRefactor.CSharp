using System;

struct Counter
{
    public int Count;

    public void Bump() => Count++;
}

class Program
{
    static void Main()
    {
        var counters = new Counter[1];
        /*[*/(counters[0])/*]*/.Bump();
        if (counters[0].Count != 1)
        {
            throw new Exception("count " + counters[0].Count);
        }
    }
}
