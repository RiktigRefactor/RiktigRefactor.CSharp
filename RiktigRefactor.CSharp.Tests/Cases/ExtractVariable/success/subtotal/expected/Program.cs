using System;

class Program
{
    static int TotalCost(int price, int qty, int shipping)
    {
        var subtotal = price * qty;
        return subtotal + shipping;
    }

    static void Main()
    {
        if (TotalCost(3, 4, 5) != 17)
        {
            throw new Exception("Expected 17.");
        }
    }
}
