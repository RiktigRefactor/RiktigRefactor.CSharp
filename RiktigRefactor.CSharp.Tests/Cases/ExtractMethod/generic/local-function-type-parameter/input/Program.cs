class Program
{
    static void Main()
    {
        string Pair<TLeft>(TLeft left, int right)
            where TLeft : class
        {
            return /*[*/left.ToString() + right/*]*/;
        }

        if (Pair("a", 1) != "a1")
        {
            throw new System.Exception("The pair should be a1.");
        }
    }
}
