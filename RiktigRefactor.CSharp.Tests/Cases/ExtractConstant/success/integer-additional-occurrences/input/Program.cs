class Program
{
    static int Net(int gross) => gross - /*[*/21/*]*/;

    static int Gross(int net) => net + /*additionalOccurrences:[*/21/*additionalOccurrences:]*/;

    static void Main()
    {
        if (Net(100) != 79 || Gross(79) != 100)
        {
            throw new System.Exception("Net(100) should be 79 and Gross(79) should be 100.");
        }
    }
}
