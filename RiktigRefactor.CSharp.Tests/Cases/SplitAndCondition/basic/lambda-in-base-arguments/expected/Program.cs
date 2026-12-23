using System;

class Counter
{
    public Counter(Func<int> count) => this.Count = count();

    public int Count { get; }
}

class Program(bool isOpen, bool isLast) : Counter(() =>
{
    var count = 1;
    if (isOpen)
    {
        if (isLast)
        {
            count++;
        }
    }

    return count;
})
{
    static void Main()
    {
        if (new Program(true, true).Count != 2 || new Program(true, false).Count != 1)
        {
            throw new Exception("Expected 2 and 1.");
        }
    }
}
