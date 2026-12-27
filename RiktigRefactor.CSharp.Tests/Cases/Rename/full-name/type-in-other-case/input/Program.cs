using System;

namespace App;

class /*|*/Order
{
}

static class Program
{
    static void Main()
    {
        string[] names = { "app.order" };
        var name = names[0];
        if (Type.GetType(name, throwOnError: false, ignoreCase: true) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
