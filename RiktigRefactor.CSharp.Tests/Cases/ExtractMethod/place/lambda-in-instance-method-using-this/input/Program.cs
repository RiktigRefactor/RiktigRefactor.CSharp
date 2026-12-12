using System;

class Counter
{
    int _count = 3;

    public Func<int, int> Adder()
    {
        return amount =>
        {
            /*[*/this._count += amount;/*]*/
            return this._count;
        };
    }
}

class Program
{
    static void Main()
    {
        if (new Counter().Adder()(4) != 7)
        {
            throw new Exception("The count should be 7.");
        }
    }
}
