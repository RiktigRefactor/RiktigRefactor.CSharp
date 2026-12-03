using System;

class Counter
{
    int step = 2;

    public int Twice()
    {
        var /*|*/self = this;
        return self.step + self.step;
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
