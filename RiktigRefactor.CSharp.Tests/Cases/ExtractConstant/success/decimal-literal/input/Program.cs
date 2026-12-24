class Program
{
    static decimal WithMarkup(decimal price) => price * /*[*/1.25m/*]*/;

    static decimal Wholesale(decimal price) => price / /*additionalOccurrences:[*/1.25m/*additionalOccurrences:]*/;

    static void Main()
    {
        if (WithMarkup(8m) != 10m || Wholesale(10m) != 8m)
        {
            throw new System.Exception("WithMarkup(8) should be 10 and Wholesale(10) should be 8.");
        }
    }
}
