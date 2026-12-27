using System;

namespace App;

class HandlerAttribute(string name) : Attribute
{
    public string Name => name;
}

[Handler("App.Order")]
class Shop
{
}

class /*|*/Order
{
}

static class Program
{
    static void Main()
    {
        var name = ((HandlerAttribute)Attribute.GetCustomAttribute(typeof(Shop), typeof(HandlerAttribute))).Name;
        if (Type.GetType(name) is null)
        {
            throw new Exception("The type is found by its full name.");
        }
    }
}
