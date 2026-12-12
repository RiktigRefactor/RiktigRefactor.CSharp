enum Size
{
    Small = /*[*/1 + 1/*]*/,
}

class Program
{
    static void Main()
    {
        if ((int)Size.Small != 2)
        {
            throw new System.Exception("Small should be 2.");
        }
    }
}
