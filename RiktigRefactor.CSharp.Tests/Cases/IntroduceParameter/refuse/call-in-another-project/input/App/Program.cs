class Program
{
    static void Main()
    {
        if (Shop.Total(10) != 15)
        {
            throw new System.Exception("total");
        }
    }
}
