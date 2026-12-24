class CheckedAttribute : System.Attribute
{
}

class Program
{
    public static int Twice([Checked] int /*|*/number)
    {
        return number * 2;
    }

    static void Main()
    {
        if (Twice(3) != 6)
        {
            throw new System.Exception("Twice 3 is 6.");
        }
    }
}
