using System;

class Source<T>(T item)
{
    public T Item => item;

    public Source<TResult> Select<TResult>(Func<T, TResult> selector)
    {
        Console.WriteLine(item);
        return new Source<TResult>(selector(item));
    }
}

class Program
{
    static void Main()
    {
        var sums = from /*|*/first in new Source<int>(1)
                   let second = first + 1
                   select first + second;
        Console.WriteLine(sums.Item);
    }
}
