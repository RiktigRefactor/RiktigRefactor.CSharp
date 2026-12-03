class Program
{
    static int Negate(int value) => value * -/*[*/1/*]*/;

    static void Main()
    {
        if (Negate(5) != -5)
        {
            throw new System.Exception("Negate(5) should be -5.");
        }
    }
}
