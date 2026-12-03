class Counter
{
    int _count = 5;

    public int Plus(int amount) => _count + amount;
}

class Program
{
    static void Main()
    {
        var counter = new Counter();
        var total = counter./*|*/Plus(1);
        Check(total, 6);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
