using System;

class Program
{
    static string /*|*/Pair(decimal left, decimal right) => $"{left} {right}";

    static void Main()
    {
        var big = int.MaxValue;
        var bigger = decimal.MaxValue;
        int[] none = [];
        Check(Try(() => Pair(checked(big + 1), none[0])), "OverflowException");
        Check(Try(() => Pair(bigger + 1, none[0])), "OverflowException");
        Check(Try(() => Pair(big + 1, none[0])), "IndexOutOfRangeException");

        static string Try(Func<string> run)
        {
            try
            {
                return run();
            }
            catch (Exception exception)
            {
                return exception.GetType().Name;
            }
        }
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
