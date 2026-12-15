class Program
{
    static void Main()
    {
        long /*|*/big = Numbers.Big();
        var tripled = big * 3;
        if (tripled != 6000000000)
        {
            throw new System.Exception("The product is a long.");
        }
    }
}
