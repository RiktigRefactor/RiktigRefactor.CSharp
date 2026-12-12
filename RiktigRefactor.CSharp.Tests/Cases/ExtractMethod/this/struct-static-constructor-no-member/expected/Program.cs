struct Meter
{
    public static int Created;

    static Meter()
    {
        Created = 1;
    }

    public int Twice(int value)
    {
        return Extracted(value);
    }

    private int Extracted(int value) => value * 2;
}

class Program
{
    static void Main()
    {
        if (default(Meter).Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
