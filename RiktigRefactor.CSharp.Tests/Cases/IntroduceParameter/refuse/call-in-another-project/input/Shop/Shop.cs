public static class Shop
{
    public static int Rate() => 5;

    public static int Total(int price)
    {
        return /*[*/Rate()/*]*/ + price;
    }
}
