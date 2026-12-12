class Order
{
    static int _rate = 2;

    public int Total(int price)
    {
        return /*[*/price * _rate/*]*/;
    }
}

class Program
{
    static void Main()
    {
        if (new Order().Total(3) != 6)
        {
            throw new System.Exception("The total should be 6.");
        }
    }
}
