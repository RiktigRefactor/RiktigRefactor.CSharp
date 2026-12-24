class Program
{
    static string Size(int number)
    {
        string size;
        if (number > 9)
        {
            size = "big";
        }
        else
        {
            size = "small";
        }
#if OTHER
        System.Console.WriteLine(number);
#endif

        return /*|*/size;
    }

    static void Main()
    {
        if (Size(3) != "small" || Size(10) != "big")
        {
            throw new System.Exception("10 is big and 3 is small.");
        }
    }
}
