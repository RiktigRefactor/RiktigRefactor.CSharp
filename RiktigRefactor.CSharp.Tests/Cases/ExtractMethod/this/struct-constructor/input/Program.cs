struct Point
{
    public int X;
    public int Y;

    public Point(int x)
    {
        /*[*/this.X = x;/*]*/
        this.Y = x;
    }
}

class Program
{
    static void Main()
    {
        if (new Point(3).X != 3)
        {
            throw new System.Exception("X should be 3.");
        }
    }
}
