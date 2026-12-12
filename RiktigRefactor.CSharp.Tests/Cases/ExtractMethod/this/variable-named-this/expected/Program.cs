class Counter
{
    int count = 2;

    public int Sum(int @this) => Extracted(@this);

    private int Extracted(int @this) => @this + count;
}

class Program
{
    static void Main()
    {
        if (new Counter().Sum(3) != 5)
        {
            throw new System.Exception("The sum should be 5.");
        }
    }
}
