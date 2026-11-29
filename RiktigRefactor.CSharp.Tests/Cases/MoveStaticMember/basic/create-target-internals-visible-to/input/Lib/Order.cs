[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("App")]

namespace Shop
{
    public static class Order
    {
        internal static int /*|*/Tax(int amount) => amount / 4;
    }
}
