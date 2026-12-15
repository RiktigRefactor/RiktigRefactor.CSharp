class Program
{
    static void Main()
    {
        if (/*[*/Numbers.Big()/*]*/ * 3 != 1705032704)
        {
            throw new System.Exception("Without DEBUG, the product is an int and wraps around.");
        }
    }
}
