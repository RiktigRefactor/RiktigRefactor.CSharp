using System;

class Program
{
    static T Make<T>() => default!;

    static bool ConversionsCompareEqual<T>()
    {
        Func<T> first = Make<T>;
        /*[*/Func<T> second = Make<T>;/*]*/
        Func<T>? subscribed = first;
        subscribed -= second;
        return first == second && first.Equals(second) && subscribed is null;
    }

    static void Main()
    {
        if (!ConversionsCompareEqual<int>() || !ConversionsCompareEqual<string>())
        {
            throw new Exception("Conversions of the same method group should be equal, so one unsubscribes the other.");
        }
    }
}
