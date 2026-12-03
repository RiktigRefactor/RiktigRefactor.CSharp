class Program
{
    static int Add(int a, int b) => checked(a + b);

    static void Main()
    {
        var result = /*|*/Add(1, 2);
        Check(result, 3);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
