using System;
using System.ComponentModel;

[DefaultProperty("Total")]
class Order
{
    public int Total { get; set; }
}

class Invoice
{
    public int /*|*/Total => 3;
}

class Program
{
    static void Main()
    {
        if (TypeDescriptor.GetDefaultProperty(typeof(Order)) is null || new Invoice().Total != 3)
        {
            throw new Exception("The default property of Order is found by its name.");
        }
    }
}
