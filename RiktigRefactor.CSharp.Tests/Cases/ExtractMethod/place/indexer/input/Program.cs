class Squares
{
    public int this[int index]
    {
        get { return /*[*/index * index/*]*/; }
    }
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
