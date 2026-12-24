struct Counter
{
    public int Count;

    public void Increase() => Count++;
}

class Program
{
    static Counter counter;

    static Counter Current() => counter;

    static void Main()
    {
        /*|*/Current().Increase();
        if (counter.Count != 0)
        {
            throw new System.Exception("The copy was changed.");
        }
    }
}
