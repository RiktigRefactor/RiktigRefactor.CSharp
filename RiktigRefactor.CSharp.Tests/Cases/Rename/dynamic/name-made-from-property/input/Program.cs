using System;
using System.ComponentModel;

public class Order
{
    public int Total { get; set; } = 2;

    public bool /*|*/IsLarge() => false;
}

class Program
{
    static void Main()
    {
        if (!TypeDescriptor.GetProperties(typeof(Order))["Total"]!.ShouldSerializeValue(new Order()))
        {
            throw new Exception("No method says whether to write the property, so it is written.");
        }
    }
}
