class Order
{
    public int Quantity = 3;

    public int Total(int price)
    {
        var quantity = this.Quantity;
        return /*[*/price * quantity/*]*/;
    }
}

class Program
{
    static void Main()
    {
        if (new Order().Total(2) != 6)
        {
            throw new System.Exception("The total should be 6.");
        }
    }
}
