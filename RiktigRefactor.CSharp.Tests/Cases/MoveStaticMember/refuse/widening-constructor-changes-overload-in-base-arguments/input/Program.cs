public class Order
{
    public Order(object value) => Kind = "object";

    private Order(int value) => Kind = "int";

    public string Kind { get; }

    public static string /*|*/Describe() => new Order(1).Kind;
}
public static class Pricing
{
}
class Sale(Order order)
{
    public string Kind => order.Kind;
}
class FirstSale() : Sale(new Order(1));
class Program
{
    static void Main()
    {
        if (Order.Describe() != "int" || new FirstSale().Kind != "object")
        {
            throw new System.Exception("Only Describe may call the private constructor.");
        }
    }
}
