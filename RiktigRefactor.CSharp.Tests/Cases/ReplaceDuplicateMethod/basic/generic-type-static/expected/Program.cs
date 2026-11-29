using System.Collections.Generic;

static class Cache<T>
{
    public static readonly List<T> Items = new List<T>();

    public static int Count() => Items.Count;

    public static int Twice() => 2 * Count();
}

class Program
{
    static void Main()
    {
        Cache<int>.Items.Add(1);
        if (Cache<int>.Count() != 1 || Cache<string>.Count() != 0 || Cache<int>.Twice() != 2)
        {
            throw new System.Exception("wrong count");
        }
    }
}
