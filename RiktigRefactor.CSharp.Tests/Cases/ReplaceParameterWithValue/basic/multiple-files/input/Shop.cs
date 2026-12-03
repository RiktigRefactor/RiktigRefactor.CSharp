public class Shop
{
    public int Total(int quantity)
    {
        return Price.With(quantity, 10, 1);
    }

    public static int Discounted(int amount) => Price.With(amount, 1, 1) - 1;
}
