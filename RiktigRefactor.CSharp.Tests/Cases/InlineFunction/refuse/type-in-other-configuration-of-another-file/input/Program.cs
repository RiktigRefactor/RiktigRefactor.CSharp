class Program
{
    static long Wide() => Numbers.Big();

    static void Main()
    {
        var wide = /*|*/Wide();
        if (wide * 3 != 6000000000)
        {
            throw new System.Exception("The product is a long.");
        }
    }
}
