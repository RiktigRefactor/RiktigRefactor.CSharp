class Program
{
    static void Main()
    {
        int count = 3;
        int total = 0;
        total = Extracted(count, total);
        if (total != 3)
        {
            throw new System.Exception("The total should be 3.");
        }
    }

    private static int Extracted(int count, int total)
    {
        Audit.Record(count);
        total += count;
        return total;
    }
}
