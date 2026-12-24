class Holder
{
    public int First = 1;

    public int Second = 2;
}

namespace Shop
{
    static class Pinning
    {
        public static ref int GetPinnableReference(this Holder holder) => ref holder.First;
    }

    static unsafe class Order
    {
        public static int /*|*/Read(Holder holder)
        {
            fixed (int* pointer = holder)
            {
                return *pointer;
            }
        }
    }
}

namespace Billing
{
    static class Pinning
    {
        public static ref int GetPinnableReference(this Holder holder) => ref holder.Second;
    }

    static unsafe class Rules
    {
        public static int /*keep:|*/Peek(Holder holder)
        {
            fixed (int* pointer = holder)
            {
                return *pointer;
            }
        }
    }
}

class Program
{
    static void Main()
    {
        if (Shop.Order.Read(new Holder()) != 1)
        {
            throw new System.Exception("wrong field");
        }
    }
}
