class Program
{
    static void Main()
    {
        string Pair<TLeft>(TLeft left, int right)
            where TLeft : class
        {
            return Extracted<TLeft>(left, right);
        }

        if (Pair("a", 1) != "a1")
        {
            throw new System.Exception("The pair should be a1.");
        }
    }

    private static string Extracted<TLeft>(TLeft left, int right) where TLeft : class => left.ToString() + right;
}
