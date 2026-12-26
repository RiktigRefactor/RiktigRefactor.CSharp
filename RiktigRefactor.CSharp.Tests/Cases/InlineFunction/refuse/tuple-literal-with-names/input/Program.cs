class Program
{
    static int Middle(int start, int end)
    {
        (int low, int high) range = (start, end);
        var size = (length: range.high - range.low, half: 2);
        return range.low + (size.length / size.half);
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
