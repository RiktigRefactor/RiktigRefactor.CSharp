using System;

class Counter
{
    int _count = 3;

    public Func<int, int> Adder()
    {
        return amount =>
        {
            Extracted(amount);
            return this._count;
        };
    }

    private void Extracted(int amount)
    {
        this._count += amount;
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
