/// <summary>Uses <see cref="Shop.Order.Discount(decimal)"/>.</summary>
class Program
{
    static void Main()
    {
        if (Shop.Order.Net(100m) != 90m)
        {
            throw new System.Exception("wrong net");
        }
    }
}
