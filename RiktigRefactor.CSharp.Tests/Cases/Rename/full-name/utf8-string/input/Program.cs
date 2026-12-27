using System;

namespace App;

class /*|*/Order
{
}

static class Program
{
    static void Main()
    {
        var name = System.Text.Encoding.UTF8.GetString("App.Order"u8);
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
