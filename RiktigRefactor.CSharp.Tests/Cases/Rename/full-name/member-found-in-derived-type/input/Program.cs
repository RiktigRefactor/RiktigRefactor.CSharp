using System;

namespace App;

class Order
{
    public int /*|*/Total() => 3;
}

class LargeOrder : Order
{
}

static class Program
{
    static void Main()
    {
        string[] names = { "App.LargeOrder", "Total" };
        var (type, method) = (names[0], names[1]);
        if ((int)Type.GetType(type).GetMethod(method).Invoke(new LargeOrder(), null) != 3)
        {
            throw new Exception("The method is found by its name.");
        }
    }
}
