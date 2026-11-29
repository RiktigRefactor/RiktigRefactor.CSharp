public static class Order
{
    static int Number => 7;

    private static string Open = "[";

    public static string Describe() => /*|*/Wrap(Number);

    private static string Wrap(int value) => Open + value + "]";
}
