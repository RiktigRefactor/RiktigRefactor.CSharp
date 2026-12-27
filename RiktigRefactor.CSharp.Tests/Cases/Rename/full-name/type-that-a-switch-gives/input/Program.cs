using System;

namespace App;

class /*|*/Order
{
}

static class Program
{
    static void Main()
    {
        var name = Environment.ProcessorCount switch { 0 => "", _ => "App.Order" };
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
