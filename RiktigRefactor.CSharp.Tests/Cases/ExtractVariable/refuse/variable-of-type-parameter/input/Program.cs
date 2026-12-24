using System;

interface ICounter
{
    int Count { get; }

    void Bump();
}

struct Counter : ICounter
{
    public int Count { get; private set; }

    public void Bump() => Count++;
}

class Program
{
    static int CountAfterBump<T>(T counter)
        where T : ICounter
    {
        /*[*/counter/*]*/.Bump();
        return counter.Count;
    }

    static void Main()
    {
        if (CountAfterBump(new Counter()) != 1)
        {
            throw new Exception("the counter did not change");
        }
    }
}
