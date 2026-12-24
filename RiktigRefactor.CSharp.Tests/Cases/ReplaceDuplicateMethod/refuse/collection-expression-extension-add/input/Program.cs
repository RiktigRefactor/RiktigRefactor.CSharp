using System.Collections;
using System.Collections.Generic;

class Bag : IEnumerable<int>
{
    public int Total { get; set; }

    public IEnumerator<int> GetEnumerator() => new List<int>().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

namespace Shop
{
    static class BagFilling
    {
        public static void Add(this Bag bag, int item) => bag.Total += item;
    }

    static class Order
    {
        public static int /*|*/Fill()
        {
            Bag bag = [1, 2];
            return bag.Total;
        }
    }
}

namespace Billing
{
    static class BagFilling
    {
        public static void Add(this Bag bag, int item) => bag.Total += 10 * item;
    }

    static class Rules
    {
        public static int /*keep:|*/Load()
        {
            Bag bag = [1, 2];
            return bag.Total;
        }
    }
}

class Program
{
    static void Main()
    {
        if (Shop.Order.Fill() != 3)
        {
            throw new System.Exception("wrong fill");
        }
    }
}
