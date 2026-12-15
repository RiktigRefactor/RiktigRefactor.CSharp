class Program
{
    static void Main()
    {
        int? count = null;
        count = Extracted(count);
        if (count.Value != 5)
        {
            throw new System.Exception("The count should be 5.");
        }
    }

    private static int? Extracted(int? count)
    {
        count = 5;
        return count;
    }
}
