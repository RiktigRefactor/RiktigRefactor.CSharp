if (Special.Read() != 2)
{
    throw new System.Exception("wrong rate");
}

public class Special : Order
{
    public static int Read() => Pricing.Rate();
}
