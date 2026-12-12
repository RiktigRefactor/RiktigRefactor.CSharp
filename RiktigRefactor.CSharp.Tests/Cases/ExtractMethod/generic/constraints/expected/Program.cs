using System;
using System.Collections.Generic;

class Item : IComparable<Item>
{
    public int CompareTo(Item? other) => 1;
}

class Program
{
    static string Text(object value) => value.ToString()!;

    static string Describe<TItem, TValue, TKey, TOther, TBase>(TItem item, TValue value, TKey key, TOther other, TBase parent)
        where TItem : class, IComparable<TItem>, new()
        where TValue : struct, IComparable<TValue>
        where TKey : notnull
        where TOther : unmanaged
        where TBase : List<TItem>
    {
        string? text = Extracted<TItem, TValue, TKey, TOther, TBase>(item, value, key, other, parent);
        return text;
    }

    private static string? Extracted<TItem, TValue, TKey, TOther, TBase>(TItem item, TValue value, TKey key, TOther other, TBase parent) where TItem : class, IComparable<TItem>, new() where TValue : struct, IComparable<TValue> where TKey : notnull where TOther : unmanaged where TBase : List<TItem>
    {
        var fresh = new TItem();
        var text = $"{item.CompareTo(fresh)} {Text(value)} {Text(key)} {Text(other)} {parent.Count}";
        return text;
    }

    static void Main()
    {
        var text = Describe(new Item(), 1, "k", 2, new List<Item>());
        if (text != "1 1 k 2 0")
        {
            throw new Exception($"Got '{text}'.");
        }
    }
}
