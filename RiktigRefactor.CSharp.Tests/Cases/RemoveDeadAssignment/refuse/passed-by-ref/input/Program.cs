class Program
{
    static void Increment(ref int target)
    {
        target++;
    }

    static void Main()
    {
        int total = 1;
        /*|*/total = 5;
        Increment(ref total);
        if (total != 6)
        {
            throw new System.Exception("Expected 6.");
        }
    }
}
