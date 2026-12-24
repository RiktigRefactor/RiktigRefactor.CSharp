class Order<T>
{
    public int Price = 3;
}

class Program
{
    static int /*|*/Total(Order<int> order) => order.Price;

    static void Main()
    {
        if (Total(new Order<int>()) != 3)
        {
            throw new System.Exception("The method gives the same as before.");
        }
    }
}
