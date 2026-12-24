class Program
{
    public static int Twice(int /*|*/number)
    {
        return number * 2;
    }

#if OTHER
    static int Other() => Twice(4);
#endif

    static void Main()
    {
        if (Twice(3) != 6)
        {
            throw new System.Exception("Twice 3 is 6.");
        }
    }
}
