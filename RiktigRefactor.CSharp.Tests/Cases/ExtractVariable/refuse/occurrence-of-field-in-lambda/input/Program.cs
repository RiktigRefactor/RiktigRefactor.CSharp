using System;

class Program
{
    int size = 1;

    void Run()
    {
        Check(/*[*/this.size/*]*/, 1);
        Func<int> later = () => this.size;
        this.size = 5;
        Check(later(), 5);
    }

    static void Main() => new Program().Run();

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
