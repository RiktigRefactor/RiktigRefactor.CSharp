class Program
{
    public virtual int Scale(int value, int /*|*/factor)
    {
        return value * factor;
    }

    static void Main()
    {
        Check(new Program().Scale(4, 3), 12);
        Check(new Doubling().Scale(4, 3), 24);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

class Doubling : Program
{
    public override int Scale(int value, int factor)
    {
        return base.Scale(value, factor) * 2;
    }
}
