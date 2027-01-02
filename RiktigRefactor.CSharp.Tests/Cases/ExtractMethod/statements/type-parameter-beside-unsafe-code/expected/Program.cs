using System;
using System.Collections.Generic;

static unsafe class Pointers
{
    public static int Read(int* number) => *number;
}

class Program
{
    static void Main()
    {
        int number = 3;
        unsafe { Console.WriteLine(Pointers.Read(&number)); }
        string text = Describe(5, new List<int> { 1, 2 });
        Console.WriteLine(text);
        if (text != "5 5 3")
            throw new Exception(text);
    }

    // Each use of `item` copies it, and the members of `items` belong to an object.
    static string Describe<TItem, TItems>(TItem item, TItems items)
        where TItems : class, ICollection<TItem>
    {
        items.Add(item);
        string text = Extracted<TItem, TItems>(item, items);
        return text;
    }

    private static string Extracted<TItem, TItems>(TItem item, TItems items) where TItems : class, ICollection<TItem>
    {
        TItem copy = item;
        string text = $"{item} {copy} {items.Count}";
        return text;
    }
}
