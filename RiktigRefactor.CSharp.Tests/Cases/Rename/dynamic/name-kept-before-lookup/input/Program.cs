using System;

class Order
{
    public int /*|*/Total => 1;
}

class Program
{
    static readonly string[] Columns = { "Total" };

    static void Main()
    {
        foreach (var column in Columns)
        {
            if (typeof(Order).GetProperty(column) is null)
            {
                throw new Exception("Reflection finds the property by the name that the array keeps.");
            }
        }
    }
}
