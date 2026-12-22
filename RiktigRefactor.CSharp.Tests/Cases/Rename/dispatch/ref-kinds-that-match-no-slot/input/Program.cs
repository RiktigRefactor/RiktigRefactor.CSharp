using System;

interface ICounter
{
    string Next(ref int count);
}

class Counter : ICounter
{
    public string Next(ref int count) => "next";

    public virtual string /*|*/Reset(out int count)
    {
        count = 0;
        return "reset";
    }
}

class Program
{
    static void Main()
    {
        if (new Counter().Reset(out var count) != "reset" || ((ICounter)new Counter()).Next(ref count) != "next")
            throw new Exception("another method is called");
    }
}
