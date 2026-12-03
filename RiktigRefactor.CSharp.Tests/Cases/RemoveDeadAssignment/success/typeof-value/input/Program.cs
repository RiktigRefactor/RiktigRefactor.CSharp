class Program
{
    static int Compute(int n)
    {
        System.Type /*|*/type = typeof(string);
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
