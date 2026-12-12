class Program
{
    static void Main()
    {
        int big = int.MaxValue;
        try
        {
            var sum = checked(/*[*/big + 1/*]*/);
            throw new System.Exception($"The sum should overflow but is {sum}.");
        }
        catch (System.OverflowException)
        {
        }
    }
}
