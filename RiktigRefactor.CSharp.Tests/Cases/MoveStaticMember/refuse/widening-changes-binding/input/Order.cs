public class Order
{
    public static string Describe() => /*|*/Name();

    private static string Name() => Kind("x");

    private static string Kind(string value) => "string";

    public static string Kind(object value) => "object";
}

public class Special
{
    public static string Show() => Order.Kind("x");
}
