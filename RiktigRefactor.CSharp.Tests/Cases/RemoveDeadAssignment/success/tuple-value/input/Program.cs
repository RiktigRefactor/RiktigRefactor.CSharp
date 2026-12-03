class Program
{
    static int Compute(int n)
    {
        (int, string) /*|*/pair = (1, "one");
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
