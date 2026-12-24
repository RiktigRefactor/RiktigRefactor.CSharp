class Program
{
    static void Main()
    {
        var sum = 0;
        if (sum > 0)
            /*|*/foreach (var number in new[] { 1, 2 })
            {
                sum += number;
            }

        if (sum != 0)
        {
            throw new System.Exception("The condition is false.");
        }
    }
}
