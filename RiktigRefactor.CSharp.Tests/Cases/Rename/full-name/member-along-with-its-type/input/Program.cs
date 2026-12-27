using System;

namespace App;

class Order
{
    public static int /*|*/Total() => 3;
}

static class Program
{
    static void Main()
    {
        string[] names = { "App.Order:Total" };
        var parts = names[0].Split(':');
        var (type, method) = (parts[0], parts[1]);
        if ((int)Type.GetType(type).GetMethod(method).Invoke(null, null) != 3)
        {
            throw new Exception("The method is found by its name.");
        }
    }
}
