using System.Collections.Generic;

static class Cache<T>
{
    public static readonly List<T> Items = new List<T>();

    public static int /*keep:|*/Count() => Items.Count;

    public static int /*|*/Size() => Items.Count;

    public static int Twice() => 2 * Size();
}

class Program
{
    static void Main()
    {
        Cache<int>.Items.Add(1);
        if (Cache<int>.Size() != 1 || Cache<string>.Size() != 0 || Cache<int>.Twice() != 2)
        {
            throw new System.Exception("wrong count");
        }
    }
}
