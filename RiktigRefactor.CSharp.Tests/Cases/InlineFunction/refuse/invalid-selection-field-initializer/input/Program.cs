class Program
{
    static int Twice(int value) => value * 2;

    static int Field = /*|*/Twice(3);

    static void Main()
    {
        Check(Field, 6);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
