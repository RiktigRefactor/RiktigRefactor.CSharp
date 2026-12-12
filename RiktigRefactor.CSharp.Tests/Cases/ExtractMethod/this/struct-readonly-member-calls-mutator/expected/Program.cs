struct Counter
{
    public int Value;

    public int Bump()
    {
        this.Value++;
        return this.Value;
    }

    public readonly int Peek()
    {
        return Extracted() + this.Value;
    }

    private readonly int Extracted() => this.Bump() * 10;
}

class Program
{
    static void Main()
    {
        var counter = new Counter { Value = 1 };
        var peeked = counter.Peek();
        if (peeked != 21 || counter.Value != 1)
        {
            throw new System.Exception($"Expected 21 and 1 but got {peeked} and {counter.Value}.");
        }
    }
}
