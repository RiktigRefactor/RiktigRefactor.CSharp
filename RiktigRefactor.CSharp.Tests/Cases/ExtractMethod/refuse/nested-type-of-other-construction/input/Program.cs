using System;

class Box<T>
{
    public class Item
    {
        public string Name => typeof(T).Name;
    }

    static Box<string>.Item Make() => new();

    public static string NameOfMade()
    {
        var item = /*[*/Make()/*]*/;
        return item.Name;
    }
}

class Program
{
    static void Main()
    {
        if (Box<int>.NameOfMade() != "String")
        {
            throw new Exception(Box<int>.NameOfMade());
        }
    }
}
