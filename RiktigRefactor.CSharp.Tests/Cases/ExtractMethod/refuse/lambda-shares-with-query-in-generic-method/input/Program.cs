using System;

class Numbers
{
    public Delegate? Selector;

    public Numbers Select(Func<int, int> selector)
    {
        Selector = selector;
        return this;
    }
}

class Program
{
    static bool ShareTarget<T>(Numbers numbers)
    {
        var next = from number in numbers select number + 1;
        Func<int> one;
        /*[*/one = () => 1;/*]*/
        return ReferenceEquals(one.Target, next.Selector!.Target);
    }

    static void Main()
    {
        if (!ShareTarget<int>(new Numbers()))
        {
            throw new Exception("The lambdas should share their target.");
        }
    }
}
