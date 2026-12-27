using System;

namespace App;

class /*|*/Box<T>
{
}

static class Program
{
    static void Main()
    {
        string[] names = { "App.Box`1" };
        var name = names[0];
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
