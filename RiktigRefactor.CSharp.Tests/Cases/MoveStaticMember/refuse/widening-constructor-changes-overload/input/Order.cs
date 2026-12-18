public class Order
{
    public Order(object value) => Kind = "object";

    private Order(int value) => Kind = "int";

    public string Kind { get; }

    public static string /*|*/Describe() => new Order(1).Kind;
}
