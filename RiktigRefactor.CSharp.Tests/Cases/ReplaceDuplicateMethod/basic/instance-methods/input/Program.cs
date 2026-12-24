class Counter
{
    int count;

    public int /*keep:|*/Next(int step)
    {
        count += step;
        return count;
    }

    public int /*|*/Advance(int by)
    {
        count += by;
        return count;
    }

    public int Twice() => Advance(1) + this.Advance(1);
}

class Program
{
    static void Main()
    {
        var counter = new Counter();
        Counter? maybe = counter;
        var twice = counter.Twice();
        var later = maybe?.Advance(10);
        if (twice != 3 || later != 12)
        {
            throw new System.Exception("wrong count");
        }
    }
}
