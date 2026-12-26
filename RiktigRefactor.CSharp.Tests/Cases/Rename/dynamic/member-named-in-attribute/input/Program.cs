using System;
using System.ComponentModel;

[DefaultProperty("Total")]
class Order
{
    public int /*|*/Total { get; set; }
}

class Program
{
    static void Main()
    {
        if (TypeDescriptor.GetDefaultProperty(typeof(Order)) is null)
        {
            throw new Exception("The default property is found by its name.");
        }
    }
}
