class Program
{
    static void Main()
    {
        int big = int.MaxValue;
        int sum;
        unchecked
        {
            /*[*/sum = big + 1;/*]*/
        }

        if (sum != int.MinValue)
        {
            throw new System.Exception("The sum should wrap around.");
        }
    }
}
