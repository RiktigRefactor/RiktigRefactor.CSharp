using System;

class Program
{
    struct Counter
    {
        public int Count;

        public void Add() => this.Count++;
    }

    static void Main()
    {
        var first = new Counter();
        var second = new Counter();
        (/*[*/first.Count == 0 ? ref first : ref second/*]*/).Add();
        if (first.Count != 1)
        {
            throw new Exception("Expected the first counter to count.");
        }
    }
}
