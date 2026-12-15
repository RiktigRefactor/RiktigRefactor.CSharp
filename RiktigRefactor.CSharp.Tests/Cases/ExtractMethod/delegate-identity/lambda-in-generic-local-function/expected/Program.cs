using System;

class Program
{
    static void Main()
    {
        Func<int, int> Make<U>()
        {
            Func<int, int> f;
            f = Extracted<U>();
            return f;
        }

        var first = Make<string>();
        var second = Make<string>();
        Func<int, int>? subscribed = first;
        subscribed -= second;
        if (first != second || !first.Equals(second) || subscribed is not null || first(1) != 2)
        {
            throw new Exception("Delegates made from the same lambda should be equal, so one unsubscribes the other.");
        }
    }

    private static Func<int, int> Extracted<U>()
    {
        Func<int, int> f;
        f = v => v + 1;
        return f;
    }
}
