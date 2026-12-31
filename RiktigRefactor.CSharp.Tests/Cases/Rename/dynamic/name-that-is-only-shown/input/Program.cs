using System;

class Order
{
    public int /*|*/Total => 1;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Total");
        if (new Order().Total != 1)
        {
            throw new Exception("The text is printed, and nothing looks for a property.");
        }
    }
}
