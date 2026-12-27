using System;

namespace App;

class /*|*/Order
{
}

static class Program
{
    const string Prefix = "App";

    static void Main()
    {
        var suffix = "";
        var name = suffix + Prefix + '.' + "Or" + "der";
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
