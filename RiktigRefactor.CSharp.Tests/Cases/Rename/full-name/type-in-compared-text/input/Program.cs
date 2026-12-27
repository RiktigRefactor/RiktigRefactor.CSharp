using System;

namespace App;

class /*|*/Order
{
}

static class Program
{
    static void Main()
    {
        object order = new Order();
        if (!"App.Order".Equals(order.GetType().FullName))
        {
            throw new Exception("The full name of the type is compared.");
        }
    }
}
