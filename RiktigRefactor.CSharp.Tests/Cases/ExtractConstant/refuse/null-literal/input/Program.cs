class Program
{
    static string? Nothing() => /*[*/null/*]*/;

    static void Main()
    {
        if (Nothing() is not null)
        {
            throw new System.Exception("Nothing should give null.");
        }
    }
}
