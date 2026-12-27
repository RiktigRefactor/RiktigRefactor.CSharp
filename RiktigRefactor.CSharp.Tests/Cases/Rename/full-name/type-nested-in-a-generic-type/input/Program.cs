using System;

namespace App;

class Shop<T>
{
    public class /*|*/Order
    {
    }
}

static class Program
{
    static void Main()
    {
        string[] names = { "App.Shop`1+Order" };
        var name = names[0];
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
