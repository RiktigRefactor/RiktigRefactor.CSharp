class Program
{
    static long Double(long value)
    {
        return value * 2;
    }

    static long Run(int number)
    {
        return /*|*/Double(number);
    }

    static void Main()
    {
        if (Run(int.MaxValue) != 4294967294L)
        {
            throw new System.Exception("The argument was not converted to long before the multiplication.");
        }
    }
}
