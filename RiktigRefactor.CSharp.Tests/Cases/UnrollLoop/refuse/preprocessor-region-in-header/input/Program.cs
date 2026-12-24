class Program
{
    static void Main()
    {
        var sum = 0;
        /*|*/for (var i = 0;
#pragma warning disable CS0168
            i < 3;
            i++)
        {
            sum += i;
        }

        if (sum != 3)
        {
            throw new System.Exception("0, 1 and 2 are 3.");
        }
    }
}
