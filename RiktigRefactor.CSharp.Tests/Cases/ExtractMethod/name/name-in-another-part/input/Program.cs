partial class Calculator
{
    public static int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }
}

class Program
{
    static void Main()
    {
        if (Calculator.Twice(4) != 8 || Calculator.Ten() != 10)
        {
            throw new System.Exception("The results should be 8 and 10.");
        }
    }
}
