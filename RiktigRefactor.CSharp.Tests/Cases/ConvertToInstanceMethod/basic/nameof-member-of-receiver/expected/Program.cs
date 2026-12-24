using System;

class Order
{
    public int Price;

    public string Describe() => nameof(this.Price) + " " + this.Price;
}

class Orders
{
}

class Program
{
    static void Main()
    {
        var order = new Order { Price = 4 };
        var text = order.Describe();
        if (text != "Price 4")
        {
            throw new Exception(text);
        }
    }
}
