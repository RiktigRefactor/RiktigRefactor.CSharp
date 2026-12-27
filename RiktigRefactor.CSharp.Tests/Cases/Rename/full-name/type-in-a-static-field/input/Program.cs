using System;

namespace App;

class /*|*/Order
{
}

static class Program
{
    static readonly string kept = "App.Order";

    static void Main()
    {
        var name = kept;
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
