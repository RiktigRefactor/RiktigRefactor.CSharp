class Program
{
    static int Twice(int value = /*[*/2 + 2/*]*/) => value * 2;

    static void Main()
    {
        if (Twice() != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
