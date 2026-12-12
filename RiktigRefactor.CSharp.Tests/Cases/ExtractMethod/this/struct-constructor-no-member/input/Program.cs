struct Point
{
    public int X;

    public Point(int x)
    {
        this.X = /*[*/x * 2/*]*/;
    }
}

class Program
{
    static void Main()
    {
        if (new Point(3).X != 6)
        {
            throw new System.Exception("X should be 6.");
        }
    }
}
