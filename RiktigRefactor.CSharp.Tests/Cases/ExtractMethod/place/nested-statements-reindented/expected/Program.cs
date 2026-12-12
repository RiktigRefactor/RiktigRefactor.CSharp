class Program
{
    static void Main()
    {
        var total = 0;
        for (var index = 0; index < 3; index++)
        {
            if (index > 0)
            {
                total = Extracted(index, total);
            }
        }

        if (total != 11)
        {
            throw new System.Exception("The total should be 11.");
        }
    }

    private static int Extracted(int index, int total)
    {
        if (index % 2 == 0)
        {
            total += 10;
        }
        else
        {
            total += 1;
        }
        return total;
    }
}
