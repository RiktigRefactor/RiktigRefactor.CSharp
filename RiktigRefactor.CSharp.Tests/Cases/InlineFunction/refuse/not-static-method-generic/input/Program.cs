class Program
{
    static T Identity<T>(T value) => value;

    static void Main()
    {
        var number = /*|*/Identity(3);
        Check(number, 3);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
