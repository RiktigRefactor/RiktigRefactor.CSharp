static class Describer
{
    public static string /*keep:|*/Describe(object value) => "object " + value;

    public static string Describe(string text) => "string " + text;

    public static string /*|*/Show(object value) => "object " + value;
}

class Program
{
    static void Main()
    {
        if (Describer.Show("x") != "object x")
        {
            throw new System.Exception("wrong description");
        }
    }
}
