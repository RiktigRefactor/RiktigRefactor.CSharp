struct Point
{
    public int X;

    public int Twice
    {
        readonly get { return /*[*/this.X * 2/*]*/; }
        set { this.X = value / 2; }
    }
}

class Program
{
    static void Main()
    {
        var point = new Point { X = 3 };
        if (point.Twice != 6)
        {
            throw new System.Exception("Twice should be 6.");
        }
    }
}
