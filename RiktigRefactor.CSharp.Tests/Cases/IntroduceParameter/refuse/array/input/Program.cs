class Program
{
    static int Total(int price)
    {
        return Sum(/*[*/new[] { 2, 3 }/*]*/) + price;
    }

    static int Sum(int[] numbers) => numbers[0] + numbers[1];

    static void Main()
    {
        Check(Total(10), 15);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
