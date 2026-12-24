using System;

class Program
{
    interface ICounter
    {
        int Count { get; }

        void Add();
    }

    struct Counter : ICounter
    {
        public int Count { get; private set; }

        public void Add() => this.Count++;
    }

    static int CountTwice<T>(T counter)
        where T : ICounter
    {
        var /*|*/copy = counter;
        copy.Add();
        return counter.Count;
    }

    static void Main()
    {
        if (CountTwice(new Counter()) != 0)
        {
            throw new Exception("Expected only the copy to count.");
        }
    }
}
