class Program
{
    static int Net(int gross) => gross - /*[*/21/*]*/;

    static int Gross(int net) => net + /*additionalOccurrences:[*/22/*additionalOccurrences:]*/;

    static void Main()
    {
        if (Net(100) != 79 || Gross(79) != 101)
        {
            throw new System.Exception("Net(100) should be 79 and Gross(79) should be 101.");
        }
    }
}
