class Program
{
    static int Twice(int number)
    {
        return /*[*/number * 2/*]*/;
    }

    static void Main()
    {
        var number = int.MaxValue;
        checked
        {
            Check(Twice(number), -2);
        }
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
