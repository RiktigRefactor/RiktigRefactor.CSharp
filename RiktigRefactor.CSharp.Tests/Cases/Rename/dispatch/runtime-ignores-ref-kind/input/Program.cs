using System;

interface ICounter
{
    string Next(ref int count) => "interface";
}

class Counter : ICounter
{
    public virtual string /*|*/Reset(out int count)
    {
        count = 0;
        return "class";
    }
}

class Program
{
    static void Main()
    {
        var count = 1;
        if (((ICounter)new Counter()).Next(ref count) != "interface")
            throw new Exception("another method fills the slot");
    }
}
