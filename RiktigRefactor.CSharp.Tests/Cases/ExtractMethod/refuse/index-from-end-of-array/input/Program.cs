using System;

struct Counter
{
    public int Count;

    public void Increase() => Count++;
}

class Program
{
    static void Main()
    {
        var counters = new Counter[2];
        /*[*/counters[^1]/*]*/.Increase();
        if (counters[1].Count != 1)
        {
            throw new Exception("The counter in the array should change.");
        }
    }
}
