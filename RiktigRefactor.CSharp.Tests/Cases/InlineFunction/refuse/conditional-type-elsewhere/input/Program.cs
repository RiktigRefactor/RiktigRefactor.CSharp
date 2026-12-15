class Program
{
    static void Main()
    {
        var wide = Numbers./*|*/Wide();
        if (wide * 3 != 6000000000)
        {
            throw new System.Exception("The product is a long.");
        }
    }
}
