class Program
{
    static string NameOf<T>()
    {
        return /*[*/typeof(T).Name + "!"/*]*/;
    }

    static void Main()
    {
        if (NameOf<int>() != "Int32!")
        {
            throw new System.Exception("The name should be Int32!.");
        }
    }
}
