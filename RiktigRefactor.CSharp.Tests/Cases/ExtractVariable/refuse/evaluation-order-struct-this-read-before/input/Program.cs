using System;

struct Counter
{
    int count;

    int Add() => ++count;

    static int Difference(Counter before, int after) => after - before.count;

    public int Step() => Run();

    int Run()
    {
        return Difference(this, /*[*/Add()/*]*/);
    }
}

class Program
{
    static void Main()
    {
        var difference = new Counter().Step();
        if (difference != 1)
        {
            throw new Exception("difference " + difference);
        }
    }
}
