using System;

class Program
{
    static string Pair(decimal right, decimal left) => $"{left} {right}";

    static void Main()
    {
        var big = int.MaxValue;
        var bigger = decimal.MaxValue;
        int[] none = [];
        Check(Try(() => Pair(left: checked(big + 1), right: none[0])), "OverflowException");
        Check(Try(() => Pair(left: bigger + 1, right: none[0])), "OverflowException");
        Check(Try(() => Pair(none[0], big + 1)), "IndexOutOfRangeException");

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
