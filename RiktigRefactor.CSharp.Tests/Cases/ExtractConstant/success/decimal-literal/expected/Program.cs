class Program
{
    private const decimal Markup = 1.25m;
    static decimal WithMarkup(decimal price) => price * Markup;

    static decimal Wholesale(decimal price) => price / Markup;

    static void Main()
    {
        if (WithMarkup(8m) != 10m || Wholesale(10m) != 8m)
        {
            throw new System.Exception("WithMarkup(8) should be 10 and Wholesale(10) should be 8.");
        }
    }
}
