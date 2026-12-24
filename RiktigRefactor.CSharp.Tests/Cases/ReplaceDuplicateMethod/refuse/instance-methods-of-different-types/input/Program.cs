class Order
{
    public int /*|*/Double(int value) => value * 2;
}

class Pricing
{
    public int /*keep:|*/Twice(int value) => value * 2;
}

class Program
{
    static void Main()
    {
        if (new Order().Double(2) != 4 || new Pricing().Twice(1) != 2)
        {
            throw new System.Exception("wrong double");
        }
    }
}
