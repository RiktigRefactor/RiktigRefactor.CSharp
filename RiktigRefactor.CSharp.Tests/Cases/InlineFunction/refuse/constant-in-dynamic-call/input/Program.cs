class Program
{
    static int Five() => 5;

    static string Kind(byte value, object other) => "byte";

    static string Kind(object value, object other) => "object";

    static void Main()
    {
        dynamic other = 1;
        string result = Kind(/*|*/Five(), other);
        if (result != "object")
        {
            throw new System.Exception("The result of a call is not a constant: " + result + "");
        }
    }
}
