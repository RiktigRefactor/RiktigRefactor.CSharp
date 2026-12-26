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
        var middle = /*|*/Middle(2, 8);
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
