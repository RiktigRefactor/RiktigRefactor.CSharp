class Program
{
    static int Add(int a, int b) => a + b;

    static void Main()
    {
        var one = 1; var result = /*|*/Add(one, 2);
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
