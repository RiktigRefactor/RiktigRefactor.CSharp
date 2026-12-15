using System;

class Program
{
    static T Make<T>() => default!;

    static bool ConversionsShareADelegate<T>()
    {
        Func<T> first = Make<T>;
        /*[*/Func<T> second = Make<T>;/*]*/
        return ReferenceEquals(first, second);
    }

    static void Main()
    {
        if (!ConversionsShareADelegate<int>())
        {
            throw new Exception("Both conversions in the method should give the delegate that the compiler keeps for it.");
        }
    }
}
