using System;

namespace App;

class /*|*/Order
{
}

static class Program
{
    static void Main()
    {
        string[] names = { "App.Purchase" };
        var name = names[0];
        if (Type.GetType(name) is not null)
        {
            throw new Exception("No type has the name.");
        }
    }
}
