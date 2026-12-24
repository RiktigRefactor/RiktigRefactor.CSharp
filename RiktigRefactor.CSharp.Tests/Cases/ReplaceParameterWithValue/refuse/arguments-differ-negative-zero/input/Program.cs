class Program
{
    static string Write(double /*|*/number)
    {
        return number.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    static void Main()
    {
        if (Write(0.0) + Write(-0.0) != "0-0")
        {
            throw new System.Exception("Each call writes its own value.");
        }
    }
}
