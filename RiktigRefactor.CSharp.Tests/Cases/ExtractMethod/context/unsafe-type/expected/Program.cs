struct Pair
{
    public int Left;
    public long Right;
}

unsafe class Program
{
    static int Size()
    {
        return Extracted();
    }

    private static int Extracted() => sizeof(Pair) + 0;

    static void Main()
    {
        if (Size() != 16)
        {
            throw new System.Exception("The size should be 16.");
        }
    }
}
