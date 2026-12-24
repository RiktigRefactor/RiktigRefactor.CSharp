using System;

class Counter(int count)
{
    void Add() => count++;

    public int AddAndGetOld()
    {
        var /*|*/old = count;
        Add();
        return old + old;
    }
}

class Program
{
    static void Main()
    {
        var doubled = new Counter(5).AddAndGetOld();
        if (doubled != 10)
        {
            throw new Exception("doubled " + doubled);
        }
    }
}
