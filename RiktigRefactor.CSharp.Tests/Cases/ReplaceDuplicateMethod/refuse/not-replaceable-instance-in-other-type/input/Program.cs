class First
{
    public int /*keep:|*/Twice(int number) => number * 2;
}

class Second
{
    public int /*|*/Twice(int number) => number * 2;
}

class Program
{
    static void Main()
    {
        if (new First().Twice(3) + new Second().Twice(3) != 12)
        {
            throw new System.Exception("Both methods give the same.");
        }
    }
}
