class Order
{
}

class Program
{
    public static void Write()
    {
    }

    static System.Action /*|*/Writer(Order order) => Program.Write;

    static void Main()
    {
        System.Action write = Program.Write;
        if (!ReferenceEquals(write, Writer(new Order())))
        {
            throw new System.Exception("The code of this type shares the delegate.");
        }
    }
}
