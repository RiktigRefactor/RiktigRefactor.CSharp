using System;

namespace App;

class /*|*/Shop
{
    public class Order
    {
    }
}

static class Program
{
    static void Main()
    {
        string[] names = { "App.Shop+Order" };
        var name = names[0];
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
