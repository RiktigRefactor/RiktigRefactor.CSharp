struct Pair
{
    public int Left;
    public long Right;
}

class Program
{
    static int Size()
    {
        unsafe
        {
            return /*[*/sizeof(Pair) + 0/*]*/;
        }
    }

    static void Main()
    {
        if (Size() != 16)
        {
            throw new System.Exception("The size should be 16.");
        }
    }
}
