public static class Pricing
{
    public static string Describe()
    {
        Order fromText = new("x");
        return new Order(1).Kind + " " + fromText.Kind;
    }
}
