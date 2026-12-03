class Program
{
    static int Compute(int n)
    {
        var scratch = 0;
        /*|*/scratch = 42;
        return n * 2;
    }

    static void Main()
    {
        if (Compute(4) != 8)
        {
            throw new System.Exception("Expected 8.");
        }
    }
}
