struct Counter
{
    public int Count;

    public int /*|*/Next() => ++Count;

    public readonly int Peek() => Next();
}

class Program
{
    static void Main()
    {
        var counter = new Counter();
        if (counter.Peek() + counter.Count != 1)
        {
            throw new System.Exception("The copy was changed, not the counter.");
        }
    }
}
