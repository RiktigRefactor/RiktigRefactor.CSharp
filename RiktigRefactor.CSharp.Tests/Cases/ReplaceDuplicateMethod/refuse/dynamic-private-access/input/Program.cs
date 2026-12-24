class Order
{
    private int secret = 7;

    public static int /*|*/Peek(object order)
    {
        dynamic value = order;
        return value.secret;
    }
}

class Pricing
{
    public static int /*keep:|*/Look(object order)
    {
        dynamic value = order;
        return value.secret;
    }
}

class Program
{
    static void Main()
    {
        if (Order.Peek(new Order()) != 7)
        {
            throw new System.Exception("wrong secret");
        }
    }
}
