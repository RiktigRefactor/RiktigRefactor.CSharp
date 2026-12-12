class Program
{
    static string Describe<T>(T value)
        where T : allows ref struct
    {
        return /*[*/typeof(T).Name + "!"/*]*/;
    }

    static void Main()
    {
        if (Describe(1) != "Int32!")
        {
            throw new System.Exception("The description should be Int32!.");
        }
    }
}
