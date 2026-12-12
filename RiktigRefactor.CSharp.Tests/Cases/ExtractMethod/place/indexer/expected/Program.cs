class Squares
{
    public int this[int index]
    {
        get { return Extracted(index); }
    }

    private static int Extracted(int index) => index * index;
}

class Program
{
    static void Main()
    {
        if (new Squares()[3] != 9)
        {
            throw new System.Exception("The square should be 9.");
        }
    }
}
