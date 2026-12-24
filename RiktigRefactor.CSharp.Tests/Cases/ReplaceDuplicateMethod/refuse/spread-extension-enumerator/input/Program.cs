using System.Collections.Generic;

class Pair
{
    public int First = 1;

    public int Second = 2;
}

namespace Shop
{
    static class Enumeration
    {
        public static IEnumerator<int> GetEnumerator(this Pair pair)
        {
            yield return pair.First;
        }
    }

    static class Order
    {
        public static int /*|*/Lead(Pair pair)
        {
            int[] items = [.. pair];
            return items[0];
        }
    }
}

namespace Billing
{
    static class Enumeration
    {
        public static IEnumerator<int> GetEnumerator(this Pair pair)
        {
            yield return pair.Second;
        }
    }

    static class Rules
    {
        public static int /*keep:|*/Head(Pair pair)
        {
            int[] items = [.. pair];
            return items[0];
        }
    }
}

class Program
{
    static void Main()
    {
        if (Shop.Order.Lead(new Pair()) != 1)
        {
            throw new System.Exception("wrong item");
        }
    }
}
