class Order
{
    int _quantity = 3;

    int Price() => 2;

    public int Total()
    {
        int total = Extracted();
        return total;
    }

    private int Extracted()
    {
        var total = Price() * _quantity;
        return total;
    }
}

class Program
{
    static void Main()
    {
        if (new Order().Total() != 6)
        {
            throw new System.Exception("The total should be 6.");
        }
    }
}
