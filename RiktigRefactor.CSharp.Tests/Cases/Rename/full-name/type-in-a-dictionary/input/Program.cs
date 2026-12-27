using System;
using System.Collections.Generic;

namespace App;

class /*|*/Order
{
}

static class Program
{
    static void Main()
    {
        var names = new Dictionary<string, string> { ["o"] = "App.Order" };
        var name = names["o"];
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
