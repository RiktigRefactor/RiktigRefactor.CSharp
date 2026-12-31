using System;

class Order
{
    public int /*|*/Total => 1;
}

class Program
{
    static void Main()
    {
        var columns = new[] { "Count", "Price" };
        var found = Array.Find(columns, column => column == "Total");
        if (found is not null || new Order().Total != 1)
        {
            throw new Exception("The lambda compares texts, and looks for no property.");
        }
    }
}
