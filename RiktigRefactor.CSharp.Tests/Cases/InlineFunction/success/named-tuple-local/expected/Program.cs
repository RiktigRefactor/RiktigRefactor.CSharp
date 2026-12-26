class Program
{
    static int Middle(int start, int end)
    {
        (int low, int high) range = (start, end);
        range.high -= range.low;
        return range.low + (range.high / 2);
    }

    static void Main()
    {
        int start = 2;
        int end = 8;
        (int low, int high) range = (start, end);
        range.high -= range.low;
        var middle = range.low + (range.high / 2);
        Check(middle, 5);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
