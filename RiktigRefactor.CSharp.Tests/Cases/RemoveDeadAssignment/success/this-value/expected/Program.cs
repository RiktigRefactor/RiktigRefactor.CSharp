class Program
{
    int value = 3;

    int Compute()
    {
        return value;
    }

    static void Main()
    {
        if (new Program().Compute() != 3)
        {
            throw new System.Exception("Expected 3.");
        }
    }
}
