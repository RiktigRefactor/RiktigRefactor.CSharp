class Size
{
    public static string operator +(Size size, byte value) => "byte";

    public static string operator +(Size size, object value) => "object";
}

class Program
{
    static int Five() => 5;

    static void Main()
    {
        var unit = new Size();
        var kind = unit + /*|*/Five();
        if (kind != "object")
        {
            throw new System.Exception("The result of a call is not a constant.");
        }
    }
}
