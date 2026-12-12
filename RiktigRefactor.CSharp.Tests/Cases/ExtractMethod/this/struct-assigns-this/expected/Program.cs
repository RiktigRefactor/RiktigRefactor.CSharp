struct Counter
{
    public int Value;

    public void Reset()
    {
        Extracted();
    }

    private void Extracted()
    {
        this = default;
    }
}

class Program
{
    static void Main()
    {
        var counter = new Counter { Value = 1 };
        counter.Reset();
        if (counter.Value != 0)
        {
            throw new System.Exception("The counter should be 0.");
        }
    }
}
