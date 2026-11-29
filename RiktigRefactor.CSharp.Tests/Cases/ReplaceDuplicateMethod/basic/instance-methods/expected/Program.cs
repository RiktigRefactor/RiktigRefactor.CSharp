class Counter
{
    int count;

    public int Next(int step)
    {
        count += step;
        return count;
    }

    public int Twice() => Next(1) + this.Next(1);
}

class Program
{
    static void Main()
    {
        var counter = new Counter();
        Counter? maybe = counter;
        var twice = counter.Twice();
        var later = maybe?.Next(10);
        if (twice != 3 || later != 12)
        {
            throw new System.Exception("wrong count");
        }
    }
}
