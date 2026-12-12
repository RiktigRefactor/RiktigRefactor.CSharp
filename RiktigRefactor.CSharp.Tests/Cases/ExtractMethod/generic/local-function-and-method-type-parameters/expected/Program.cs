class Program
{
    static string Outer<T>(T item)
        where T : class
    {
        string Inner<U>(U other, T mine)
            where U : class
        {
            return Extracted<T, U>(mine, other);
        }

        return Inner("b", item);
    }

    private static string Extracted<T, U>(T mine, U other) where T : class where U : class => mine.ToString() + other.ToString();

    static void Main()
    {
        if (Outer("a") != "ab")
        {
            throw new System.Exception("The result should be ab.");
        }
    }
}
