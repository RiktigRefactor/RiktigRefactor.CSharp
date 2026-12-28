class Program
{
    static int Twice(int size)
    {
        dynamic number = size;
        int doubled = number * 2;
        return doubled;
    }

    static void Main()
    {
        var result = /*|*/Twice(4);
        Check(result, 8);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
