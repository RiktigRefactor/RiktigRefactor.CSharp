class Program
{
    static void Main()
    {
        var numbers = new[] { 1, 2, 3 };
        var count = numbers./*[*/Length/*]*/;
        if (count != 3)
        {
            throw new System.Exception("There are 3 numbers.");
        }
    }
}
