class Box<T>
{
    public static int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }
}

class Program
{
    static void Main()
    {
        if (Box<int>.Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
