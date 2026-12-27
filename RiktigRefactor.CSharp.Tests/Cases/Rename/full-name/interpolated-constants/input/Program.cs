using System;

namespace App;

class /*|*/Order
{
}

static class Program
{
    const string Prefix = "App";
    const string Simple = "Order";

    static void Main()
    {
        var suffix = "";
        var name = $"{Prefix}.{Simple}{suffix}";
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
