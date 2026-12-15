using System;

class Program
{
    static T Make<T>() => default!;

    static Func<T> Maker<T>()
    {
        Func<T> make = Extracted<T>();
        return make;
    }

    private static Func<T> Extracted<T>()
    {
        Func<T> make = Make<T>;
        return make;
    }

    static void Main()
    {
        if (!ReferenceEquals(Maker<int>(), Maker<int>()) || ReferenceEquals(Maker<int>(), Maker<long>()))
        {
            throw new Exception("There should be one delegate for each type argument.");
        }
    }
}
