class Program
{
    static string Size(int number)
    {
        string size;
#if OTHER
        System.Action write = () => System.Console.WriteLine(size);
#endif
        if (number > 9)
        {
            size = "big";
        }
        else
        {
            size = "small";
        }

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
