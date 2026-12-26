using System;

class Program
{
    class Order
    {
        public int Total { get; set; }
    }

    class Money
    {
        public Order Owner = new Order();

        public static Money operator +(Money money, int amount)
        {
            money.Owner.Total += amount;
            return money;
        }
    }

    static void Main()
    {
        var money = new Money();
        var order = money.Owner;
        var before = /*[*/order.Total * 2/*]*/;
        money += 3;
        Check(order.Total * 2, 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
