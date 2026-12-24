interface IDouble
{
    int Double(int number);
}

class Both : IDouble
{
    public int /*keep:|*/Twice(int number) => number * 2;

    int IDouble./*|*/Double(int number) => number * 2;
}

class Program
{
    static void Main()
    {
        if (((IDouble)new Both()).Double(3) + new Both().Twice(3) != 12)
        {
            throw new System.Exception("Both methods give the same.");
        }
    }
}
