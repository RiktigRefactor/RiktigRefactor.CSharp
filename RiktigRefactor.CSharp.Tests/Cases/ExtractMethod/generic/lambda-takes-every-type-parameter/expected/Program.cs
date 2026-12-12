using System;

class Program
{
    static Func<int> One<T>()
    {
        Func<int> one = Extracted<T>();
        return one;
    }

    private static Func<int> Extracted<T>()
    {
        Func<int> one = () => 1;
        return one;
    }

    static void Main()
    {
        if (ReferenceEquals(One<int>(), One<string>()) || !ReferenceEquals(One<int>(), One<int>()))
        {
            throw new Exception("There should be one delegate for each type argument.");
        }
    }
}
