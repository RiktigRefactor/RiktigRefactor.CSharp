using System.Runtime.CompilerServices;

[SkipLocalsInit]
class Order
{
    public static int /*|*/First()
    {
        System.Span<int> numbers = stackalloc int[4];
        return numbers[0];
    }
}

class Pricing
{
    public static int /*keep:|*/Lead()
    {
        System.Span<int> numbers = stackalloc int[4];
        return numbers[0];
    }
}

class Program
{
    static void Main() => Order.First();
}
