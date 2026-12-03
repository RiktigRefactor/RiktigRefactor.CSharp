class Program
{
    static int Compute(int n)
    {
        var doubled = n * 2;
        int /*|*/copyOfLocal = doubled;
        int copyOfParameter = n;
        copyOfParameter = n;
        return doubled;
    }

    static void Main()
    {
        if (Compute(4) != 8)
        {
            throw new System.Exception("Expected 8.");
        }
    }
}
