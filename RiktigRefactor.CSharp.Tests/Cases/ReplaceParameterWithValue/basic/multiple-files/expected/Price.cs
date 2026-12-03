public static class Price
{
    public static int With(int amount, int unit)
    {
        int tax = 1;
        return amount * unit + tax * amount;
    }
}
