interface IScaler
{
    int Scale(int value, int factor);
}

class Program : IScaler
{
    public int Scale(int value, int /*|*/factor)
    {
        return value * factor;
    }

    static void Main()
    {
        IScaler scaler = new Program();
        Check(scaler.Scale(4, 3), 12);
        Check(new Program().Scale(5, 3), 15);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
