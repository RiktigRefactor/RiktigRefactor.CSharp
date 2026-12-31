using System;
using System.ComponentModel;

class Order
{
    int _total;

    public event EventHandler? TotalChanged;

    public int /*|*/Total
    {
        get => _total;
        set
        {
            _total = value;
            TotalChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}

class Program
{
    static void Main()
    {
        var order = new Order();
        var changes = 0;
        TypeDescriptor.GetProperties(order)[0].AddValueChanged(order, (sender, e) => changes++);
        order.Total = 3;
        if (changes != 1)
        {
            throw new Exception("The event named after the property tells that it changed.");
        }
    }
}
