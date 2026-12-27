using System;

namespace App;

class /*|*/Order
{
}

static class Program
{
    static void Main()
    {
        string[] names = { "System.Collections.Generic.List`1[App.Order]" };
        var name = names[0];
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
