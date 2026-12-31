using System;

class Order
{
    public int /*|*/Total => 1;

    public int Count => 2;
}

class Program
{
    static void Main()
    {
        var wantsTotal = Environment.ProcessorCount > 0;
        var property = typeof(Order).GetProperty(wantsTotal ? "Total" : "Count");
        if (property is null)
        {
            throw new Exception("Reflection finds the property by the name that the condition chooses.");
        }
    }
}
