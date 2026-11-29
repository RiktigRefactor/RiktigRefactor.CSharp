public class Order
{
    protected virtual int Value() => 1;

    public static int Read(Order order) => order.Value();
}

public class Special : Order
{
    protected override int Value() => 2;
}
