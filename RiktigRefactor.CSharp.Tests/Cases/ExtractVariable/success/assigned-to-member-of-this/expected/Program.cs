using System;

class Counter
{
    public int Total { get; set; } = 1;

    int Double() => Total * 2;

    public void Step()
    {
        var value = Double();
        this.Total = value + 1;
    }
}

class Program
{
    static void Main()
    {
        var counter = new Counter();
        counter.Step();
        if (counter.Total != 3)
        {
            throw new Exception("Got " + counter.Total);
        }
    }
}
