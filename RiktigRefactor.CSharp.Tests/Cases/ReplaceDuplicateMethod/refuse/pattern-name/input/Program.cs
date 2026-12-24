using System.Collections.Generic;

class Bag
{
    readonly List<int> items = new List<int> { 1, 2 };

    public List<int>.Enumerator /*keep:|*/Enumerate() => items.GetEnumerator();

    public List<int>.Enumerator /*|*/GetEnumerator() => items.GetEnumerator();
}

class Program
{
    static void Main()
    {
        var sum = 0;
        foreach (var item in new Bag())
        {
            sum += item;
        }

        if (sum != 3)
        {
            throw new System.Exception("wrong sum");
        }
    }
}
