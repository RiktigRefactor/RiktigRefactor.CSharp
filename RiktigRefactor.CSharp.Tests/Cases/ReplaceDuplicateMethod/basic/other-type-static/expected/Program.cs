using Shop;
using static Shop.Order;

class Program
{
    static void Main()
    {
        if (Order.Net(200m) != 180m || Shop.Billing.Rules.Reduction(50m) != 0m || Shop.Billing.Rules.Reduction(300m) != 30m)
        {
            throw new System.Exception("wrong discount");
        }
    }
}
