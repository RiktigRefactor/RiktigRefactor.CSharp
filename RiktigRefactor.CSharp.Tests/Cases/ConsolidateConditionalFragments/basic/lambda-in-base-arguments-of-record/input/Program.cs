using System;

record Counter
{
    public Counter(Func<int> count) => this.Count = count();

    public int Count { get; }
}

record Program(bool IsOpen) : Counter(() =>
{
    var count = 0;
    /*|*/if (IsOpen)
    {
        count += 1;
        return count;
    }
    else
    {
        count += 2;
        return count;
    }
})
{
    static void Main()
    {
        if (new Program(true).Count != 1 || new Program(false).Count != 2)
        {
            throw new Exception("Expected 1 and 2.");
        }
    }
}
