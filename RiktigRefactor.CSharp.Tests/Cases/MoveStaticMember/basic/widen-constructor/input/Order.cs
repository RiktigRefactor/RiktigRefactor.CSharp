public class Order
{
    public Order(object value) => Kind = "object";

    private Order(int value) => Kind = "int";

    Order(string value) => Kind = "string";

    public string Kind { get; }

    public static string /*|*/Describe()
    {
        Order fromText = new("x");
        return new Order(1).Kind + " " + fromText.Kind;
    }
}
