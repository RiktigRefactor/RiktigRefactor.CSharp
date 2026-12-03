class Program
{
    static int FirstEven(int[] numbers)
    {
        foreach (var number in numbers)
        {
            int found;
            if (number % 2 == 0)
            {
                found = number;
            }
            else
            {
                found = -number;
            }
            return /*|*/found;
        }
        return 0;
    }
    static void Main()
    {
        Check(FirstEven([3, 4]), -3);
        Check(FirstEven([4, 3]), 4);
        Check(FirstEven([]), 0);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
