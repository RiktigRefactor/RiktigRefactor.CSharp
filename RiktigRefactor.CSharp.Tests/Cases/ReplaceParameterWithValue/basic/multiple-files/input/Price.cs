public static class Price
{
    public static int With(int amount, int unit, int /*|*/tax)
    {
        return amount * unit + tax * amount;
    }
}
