class Program
{
    static int Twice(int size) => size * 2;

    static void Main()
    {
        var number = /*|*/Twice(4);
        while (Twice(number) < 100)
        {
            number++;
        }

        Check(number, 50);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
