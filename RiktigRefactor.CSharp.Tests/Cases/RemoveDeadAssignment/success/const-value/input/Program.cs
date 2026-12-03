class Program
{
    const int Limit = 10;

    static int Compute(int n)
    {
        int /*|*/limitCopy = Limit;
        return n + 1;
    }

    static void Main()
    {
        if (Compute(4) != 5)
        {
            throw new System.Exception("Expected 5.");
        }
    }
}
