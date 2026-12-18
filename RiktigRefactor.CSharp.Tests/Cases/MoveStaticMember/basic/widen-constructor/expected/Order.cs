public class Order
{
    public Order(object value) => Kind = "object";

    internal Order(int value) => Kind = "int";

    internal Order(string value) => Kind = "string";

    public string Kind { get; }
}
