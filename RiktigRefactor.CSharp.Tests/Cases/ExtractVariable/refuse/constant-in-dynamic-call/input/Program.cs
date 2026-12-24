class Program
{
    static string Kind(byte value, object other) => "byte";

    static string Kind(object value, object other) => "object";

    static void Main()
    {
        dynamic other = 1;
        string result = Kind(/*[*/5/*]*/, other);
        if (result != "byte")
        {
            throw new System.Exception("The constant converts to a byte: " + result + "");
        }
    }
}
