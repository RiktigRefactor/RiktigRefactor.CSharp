using Shop;
using static Shop.Order;

class Program
{
    static void Main()
    {
        if (Order.Net(200m) != 180m || Discount(50m) != 0m || Shop.Order.Discount(300m) != 30m)
        {
            throw new System.Exception("wrong discount");
        }
    }
}
