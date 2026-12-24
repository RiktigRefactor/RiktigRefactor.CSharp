class Program
{
    static string Write(decimal /*|*/number)
    {
        return number.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    static void Main()
    {
        if (Write(1.0m) + Write(1.00m) != "1.01.00")
        {
            throw new System.Exception("Each call writes its own value.");
        }
    }
}
