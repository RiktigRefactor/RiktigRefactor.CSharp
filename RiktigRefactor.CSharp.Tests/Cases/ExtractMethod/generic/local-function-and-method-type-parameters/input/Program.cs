class Program
{
    static string Outer<T>(T item)
        where T : class
    {
        string Inner<U>(U other, T mine)
            where U : class
        {
            return /*[*/mine.ToString() + other.ToString()/*]*/;
        }

        return Inner("b", item);
    }

    static void Main()
    {
        if (Outer("a") != "ab")
        {
            throw new System.Exception("The result should be ab.");
        }
    }
}
