class Program
{
    static string Describe<T>(T value)
        where T : allows ref struct
        => /*[*/typeof(T).Name + Name(value)/*]*/;

    static string Name<T>(T value)
        where T : allows ref struct
        => "!";

    static void Main()
    {
        if (Describe(1) != "Int32!")
        {
            throw new System.Exception("The result is not what it was.");
        }
    }
}
