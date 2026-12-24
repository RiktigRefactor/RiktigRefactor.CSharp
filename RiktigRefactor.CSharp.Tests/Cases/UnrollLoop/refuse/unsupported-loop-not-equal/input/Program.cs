class Program
{
    static void Main()
    {
        var sum = 0;
        /*|*/for (int i = 0; i != 3; i++)
        {
            sum += i;
        }

        if (sum != 3)
        {
            throw new System.Exception($"The sum should be 3 but is {sum}.");
        }
    }
}
