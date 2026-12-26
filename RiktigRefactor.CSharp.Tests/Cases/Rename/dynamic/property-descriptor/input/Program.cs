using System;
using System.ComponentModel;

class Order
{
    public int /*|*/Total { get; set; } = 3;
}

class Program
{
    static void Main()
    {
        if (!3.Equals(TypeDescriptor.GetProperties(typeof(Order))["Total"]?.GetValue(new Order())))
        {
            throw new Exception("The property is found by its name.");
        }
    }
}
