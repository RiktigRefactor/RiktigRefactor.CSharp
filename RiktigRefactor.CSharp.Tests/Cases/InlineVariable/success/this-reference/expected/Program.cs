using System;

class Counter
{
    int step = 2;

    public int Twice()
    {
        return this.step + this.step;
    }
}

class Program
{
    static void Main()
    {
        var twice = new Counter().Twice();
        if (twice != 4)
        {
            throw new Exception("twice " + twice);
        }
    }
}
